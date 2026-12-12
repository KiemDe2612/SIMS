using System.Globalization;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Application.Services.Import;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;

namespace SIMS.Application.Services.Grading;

/// <summary>
/// Bulk grade import for one course. All row errors are collected; valid rows are saved together
/// and the grade observers are notified once per import (one batch).
/// </summary>
public class GradeImportService : IGradeImportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<IGradeObserver> _observers;

    public GradeImportService(IUnitOfWork unitOfWork, IEnumerable<IGradeObserver> observers)
    {
        _unitOfWork = unitOfWork;
        _observers = observers;
    }

    public async Task<ImportResult> ImportAsync(Guid courseId, string actorUserId, bool actorIsAdministrator, Stream csv, CancellationToken cancellationToken = default)
    {
        var course = await _unitOfWork.Repository<Course>().GetByIdAsync(courseId)
                     ?? throw new KeyNotFoundException($"Course {courseId} was not found.");
        await EnsureActorMayGradeAsync(course, actorUserId, actorIsAdministrator);

        var records = await CsvParser.ReadRecordsAsync(csv, cancellationToken);
        if (records.Count == 0)
        {
            return new ImportResult(0, 0, 0, new[] { new ImportError(1, "The file is empty.") });
        }

        var header = records[0].Fields.Select(f => f.Trim().TrimStart('﻿')).ToList();
        var studentColumn = header.FindIndex(h => h.Equals("StudentId", StringComparison.OrdinalIgnoreCase));
        var gradeColumn = header.FindIndex(h => h.Equals("Grade", StringComparison.OrdinalIgnoreCase));
        if (studentColumn < 0 || gradeColumn < 0)
        {
            return new ImportResult(0, 0, 0, new[] { new ImportError(1, "Missing required column(s): StudentId, Grade.") });
        }

        // Three lookups for the whole file: enrollments of this course, then the students and semesters behind them.
        var enrollments = (await _unitOfWork.Repository<Enrollment>().FindAsync(e => e.CourseId == courseId)).ToList();
        var studentIds = enrollments.Select(e => e.StudentId).ToHashSet();
        var codeByStudent = (await _unitOfWork.Repository<Student>().FindAsync(s => studentIds.Contains(s.Id))).ToDictionary(s => s.Id, s => s.StudentId);
        var semesterIds = enrollments.Select(e => e.SemesterId).ToHashSet();
        var startBySemester = (await _unitOfWork.Repository<Semester>().FindAsync(s => semesterIds.Contains(s.Id))).ToDictionary(s => s.Id, s => s.StartDate);

        // A retaken course gives a student one enrollment per semester: ordering by start date makes the latest one win.
        var enrollmentByCode = new Dictionary<string, Enrollment>(StringComparer.OrdinalIgnoreCase);
        foreach (var enrollment in enrollments.OrderBy(e => startBySemester.GetValueOrDefault(e.SemesterId)))
        {
            if (codeByStudent.TryGetValue(enrollment.StudentId, out var code)) enrollmentByCode[code] = enrollment;
        }

        var errors = new List<ImportError>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var updated = 0;

        for (var i = 1; i < records.Count; i++)
        {
            var (lineNumber, fields) = records[i];
            var code = studentColumn < fields.Length ? fields[studentColumn].Trim() : string.Empty;
            var gradeText = gradeColumn < fields.Length ? fields[gradeColumn].Trim() : string.Empty;

            if (code.Length == 0) { errors.Add(new ImportError(lineNumber, "StudentId is required.")); continue; }
            if (!seen.Add(code)) { errors.Add(new ImportError(lineNumber, $"StudentId '{code}' appears more than once in the file.")); continue; }
            if (!enrollmentByCode.TryGetValue(code, out var target)) { errors.Add(new ImportError(lineNumber, $"Student '{code}' is not enrolled in {course.Code}.")); continue; }

            double? grade = null;
            if (gradeText.Length > 0)
            {
                if (!double.TryParse(gradeText, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed) || double.IsNaN(parsed))
                {
                    errors.Add(new ImportError(lineNumber, $"Grade '{gradeText}' is not a number."));
                    continue;
                }
                if (parsed < 0 || parsed > AppConstants.MaxGrade)
                {
                    errors.Add(new ImportError(lineNumber, $"Grade {gradeText} must be between 0 and {AppConstants.MaxGrade:0}."));
                    continue;
                }
                grade = parsed;
            }

            target.Grade = grade;
            _unitOfWork.Repository<Enrollment>().Update(target);
            updated++;
        }

        if (updated > 0)
        {
            await _unitOfWork.CompleteAsync();
            var eventData = new GradesImportedEvent(course.Id, course.Code, actorUserId, updated, DateTime.UtcNow);
            foreach (var observer in _observers)
            {
                await observer.OnGradesImportedAsync(eventData);
            }
        }

        var dataRows = records.Count - 1;
        return new ImportResult(dataRows, updated, dataRows - updated, errors);
    }

    private async Task EnsureActorMayGradeAsync(Course course, string actorUserId, bool actorIsAdministrator)
    {
        if (actorIsAdministrator) return;

        var faculty = (await _unitOfWork.Repository<Faculty>().FindAsync(f => f.UserId == actorUserId)).FirstOrDefault();
        if (faculty == null || course.AssignedFacultyId != faculty.Id)
        {
            throw new UnauthorizedAccessException("You can only import grades for courses assigned to you.");
        }
    }
}
