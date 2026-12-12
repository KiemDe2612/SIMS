using System.Text.Json;
using SIMS.Application.DTOs;
using SIMS.Application.Interfaces;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Exporters;

namespace SIMS.Infrastructure.Services;

public class ExportService : IExportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ExportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    private async Task LogAuditAsync(string userId, string entityName, object filterParams)
    {
        try
        {
            var audit = new AuditLog
            {
                UserId = string.IsNullOrWhiteSpace(userId) ? "Anonymous" : userId,
                Action = "Export",
                EntityName = entityName,
                EntityId = string.Empty,
                Changes = JsonSerializer.Serialize(filterParams),
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Repository<AuditLog>().AddAsync(audit);
            await _unitOfWork.CompleteAsync();
        }
        catch
        {
            // Do not fail export if audit logging encounters a secondary non-critical error
        }
    }

    private static (string ContentType, string Extension) GetMeta(ExportFormat format)
    {
        return format switch
        {
            ExportFormat.Excel => ("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ".xlsx"),
            ExportFormat.Pdf => ("application/pdf", ".pdf"),
            _ => ("text/csv; charset=utf-8", ".csv")
        };
    }

    // ==========================================
    // 1. ADMINISTRATOR EXPORTS
    // ==========================================

    public async Task<ExportResult> ExportStudentsAsync(string userId, ExportFormat format)
    {
        await LogAuditAsync(userId, "Student", new { action = "ExportStudents", format = format.ToString() });

        var headers = new[] { "Student ID", "Full Name", "Email", "Date of Birth", "Address", "Department", "Enrollment Date" };
        var meta = GetMeta(format);

        // Pre-cache lookups for performance
        var departments = (await _unitOfWork.Repository<Department>().GetAllAsync()).ToDictionary(d => d.Id, d => d.Name);
        var users = (await _unitOfWork.Repository<AppUser>().GetAllAsync()).ToDictionary(u => u.Id, u => u);

        async IAsyncEnumerable<IEnumerable<object?>> GetRowsAsync()
        {
            int page = 1;
            int pageSize = 200;
            while (true)
            {
                var (items, total) = await _unitOfWork.Repository<Student>().GetPagedAsync(page, pageSize);
                var list = items.ToList();
                if (!list.Any()) break;

                foreach (var s in list)
                {
                    users.TryGetValue(s.UserId, out var u);
                    departments.TryGetValue(s.DepartmentId, out var deptName);

                    yield return new object?[]
                    {
                        s.StudentId,
                        u != null ? $"{u.FirstName} {u.LastName}".Trim() : "N/A",
                        u?.Email ?? "N/A",
                        s.DateOfBirth.ToString("dd/MM/yyyy"),
                        s.Address,
                        deptName ?? "N/A",
                        s.EnrollmentDate.ToString("dd/MM/yyyy")
                    };
                }

                if (page * pageSize >= total) break;
                page++;
            }
        }

        byte[] bytes = format == ExportFormat.Excel
            ? await ExcelExporter.ExportAsync("Students", headers, GetRowsAsync())
            : await CsvExporter.ExportAsync(headers, GetRowsAsync());

        return new ExportResult
        {
            FileContents = bytes,
            ContentType = meta.ContentType,
            FileName = $"Students_{DateTime.Now:yyyyMMdd_HHmmss}{meta.Extension}"
        };
    }

    public async Task<ExportResult> ExportCoursesAsync(string userId, ExportFormat format)
    {
        await LogAuditAsync(userId, "Course", new { action = "ExportCourses", format = format.ToString() });

        var headers = new[] { "Course Code", "Course Title", "Description", "Credits", "Department", "Assigned Faculty", "Prerequisite" };
        var meta = GetMeta(format);

        var departments = (await _unitOfWork.Repository<Department>().GetAllAsync()).ToDictionary(d => d.Id, d => d.Name);
        var faculties = (await _unitOfWork.Repository<Faculty>().GetAllAsync()).ToDictionary(f => f.Id, f => f.FacultyId);
        var allCourses = (await _unitOfWork.Repository<Course>().GetAllAsync()).ToDictionary(c => c.Id, c => c.Code);

        async IAsyncEnumerable<IEnumerable<object?>> GetRowsAsync()
        {
            int page = 1;
            int pageSize = 200;
            while (true)
            {
                var (items, total) = await _unitOfWork.Repository<Course>().GetPagedAsync(page, pageSize);
                var list = items.ToList();
                if (!list.Any()) break;

                foreach (var c in list)
                {
                    departments.TryGetValue(c.DepartmentId, out var deptName);
                    string facultyName = c.AssignedFacultyId.HasValue && faculties.TryGetValue(c.AssignedFacultyId.Value, out var facCode)
                        ? facCode
                        : "Unassigned";

                    string prereq = c.PrerequisiteCourseId.HasValue && allCourses.TryGetValue(c.PrerequisiteCourseId.Value, out var pCode)
                        ? pCode
                        : "None";

                    yield return new object?[]
                    {
                        c.Code,
                        c.Title,
                        c.Description,
                        c.Credits,
                        deptName ?? "N/A",
                        facultyName,
                        prereq
                    };
                }

                if (page * pageSize >= total) break;
                page++;
            }
        }

        byte[] bytes = format == ExportFormat.Excel
            ? await ExcelExporter.ExportAsync("Courses", headers, GetRowsAsync())
            : await CsvExporter.ExportAsync(headers, GetRowsAsync());

        return new ExportResult
        {
            FileContents = bytes,
            ContentType = meta.ContentType,
            FileName = $"Courses_{DateTime.Now:yyyyMMdd_HHmmss}{meta.Extension}"
        };
    }

    public async Task<ExportResult> ExportEnrollmentsBySemesterAsync(string userId, Guid? semesterId, ExportFormat format)
    {
        await LogAuditAsync(userId, "Enrollment", new { action = "ExportEnrollmentsBySemester", semesterId, format = format.ToString() });

        var headers = new[] { "Student ID", "Course Code", "Course Title", "Credits", "Semester", "Enrollment Date", "Grade" };
        var meta = GetMeta(format);

        var students = (await _unitOfWork.Repository<Student>().GetAllAsync()).ToDictionary(s => s.Id, s => s.StudentId);
        var courses = (await _unitOfWork.Repository<Course>().GetAllAsync()).ToDictionary(c => c.Id, c => c);
        var semesters = (await _unitOfWork.Repository<Semester>().GetAllAsync()).ToDictionary(s => s.Id, s => s.Name);

        string semesterName = "All";
        if (semesterId.HasValue && semesters.TryGetValue(semesterId.Value, out var semName))
        {
            semesterName = semName.Replace(" ", "_");
        }

        async IAsyncEnumerable<IEnumerable<object?>> GetRowsAsync()
        {
            int page = 1;
            int pageSize = 200;
            while (true)
            {
                var (items, total) = semesterId.HasValue
                    ? await _unitOfWork.Repository<Enrollment>().GetPagedAsync(page, pageSize, e => e.SemesterId == semesterId.Value)
                    : await _unitOfWork.Repository<Enrollment>().GetPagedAsync(page, pageSize);

                var list = items.ToList();
                if (!list.Any()) break;

                foreach (var e in list)
                {
                    students.TryGetValue(e.StudentId, out var sCode);
                    courses.TryGetValue(e.CourseId, out var course);
                    semesters.TryGetValue(e.SemesterId, out var sName);

                    yield return new object?[]
                    {
                        sCode ?? "N/A",
                        course?.Code ?? "N/A",
                        course?.Title ?? "N/A",
                        course?.Credits ?? 0,
                        sName ?? "N/A",
                        e.EnrollmentDate.ToString("dd/MM/yyyy"),
                        e.Grade.HasValue ? e.Grade.Value.ToString("0.0") : "Not graded"
                    };
                }

                if (page * pageSize >= total) break;
                page++;
            }
        }

        byte[] bytes = format == ExportFormat.Excel
            ? await ExcelExporter.ExportAsync("Enrollments", headers, GetRowsAsync())
            : await CsvExporter.ExportAsync(headers, GetRowsAsync());

        return new ExportResult
        {
            FileContents = bytes,
            ContentType = meta.ContentType,
            FileName = $"Enrollments_{semesterName}_{DateTime.Now:yyyyMMdd_HHmmss}{meta.Extension}"
        };
    }

    /// <summary>The students enrolled in one course and their sign-in accounts, without loading every account.</summary>
    private async Task<(Dictionary<Guid, Student> Students, Dictionary<string, AppUser> Users)> LoadCoursePeopleAsync(Guid courseId)
    {
        var studentIds = (await _unitOfWork.Repository<Enrollment>().FindAsync(e => e.CourseId == courseId)).Select(e => e.StudentId).ToHashSet();
        var students = (await _unitOfWork.Repository<Student>().FindAsync(s => studentIds.Contains(s.Id))).ToDictionary(s => s.Id);
        var userIds = students.Values.Select(s => s.UserId).ToHashSet();
        var users = (await _unitOfWork.Repository<AppUser>().FindAsync(u => userIds.Contains(u.Id))).ToDictionary(u => u.Id);
        return (students, users);
    }

    public async Task<ExportResult> ExportCourseGradesAsync(string userId, Guid courseId, ExportFormat format)
    {
        await LogAuditAsync(userId, "CourseGrade", new { action = "ExportCourseGrades", courseId, format = format.ToString() });

        var course = await _unitOfWork.Repository<Course>().GetByIdAsync(courseId);
        if (course == null)
        {
            throw new KeyNotFoundException($"No course was found with ID {courseId}");
        }

        var headers = new[] { "Course Code", "Course Title", "Semester", "Student ID", "Student Name", "Grade", "Evaluation" };
        var meta = GetMeta(format);

        var (students, users) = await LoadCoursePeopleAsync(courseId);
        var semesters = (await _unitOfWork.Repository<Semester>().GetAllAsync()).ToDictionary(s => s.Id, s => s.Name);

        async IAsyncEnumerable<IEnumerable<object?>> GetRowsAsync()
        {
            int page = 1;
            int pageSize = 200;
            while (true)
            {
                var (items, total) = await _unitOfWork.Repository<Enrollment>().GetPagedAsync(page, pageSize, e => e.CourseId == courseId);
                var list = items.ToList();
                if (!list.Any()) break;

                foreach (var e in list)
                {
                    students.TryGetValue(e.StudentId, out var student);
                    AppUser? user = null;
                    if (student != null)
                    {
                        users.TryGetValue(student.UserId, out user);
                    }

                    semesters.TryGetValue(e.SemesterId, out var sName);

                    string eval = !e.Grade.HasValue ? "Not graded" : (e.Grade.Value >= 5.0 ? "Pass" : "Fail");

                    yield return new object?[]
                    {
                        course.Code,
                        course.Title,
                        sName ?? "N/A",
                        student?.StudentId ?? "N/A",
                        user != null ? $"{user.FirstName} {user.LastName}".Trim() : (student != null ? $"Student {student.StudentId}" : "N/A"),
                        e.Grade.HasValue ? e.Grade.Value.ToString("0.0") : "N/A",
                        eval
                    };
                }

                if (page * pageSize >= total) break;
                page++;
            }
        }

        byte[] bytes = format == ExportFormat.Excel
            ? await ExcelExporter.ExportAsync("CourseGrades", headers, GetRowsAsync())
            : await CsvExporter.ExportAsync(headers, GetRowsAsync());

        return new ExportResult
        {
            FileContents = bytes,
            ContentType = meta.ContentType,
            FileName = $"CourseGrades_{course.Code}_{DateTime.Now:yyyyMMdd_HHmmss}{meta.Extension}"
        };
    }

    // ==========================================
    // 2. FACULTY EXPORTS (PERMISSION ENFORCED)
    // ==========================================

    public async Task<ExportResult> ExportFacultyCourseGradesAsync(string facultyUserId, Guid courseId, ExportFormat format)
    {
        // Permission Check: Verify Faculty identity
        var faculties = await _unitOfWork.Repository<Faculty>().FindAsync(f => f.UserId == facultyUserId);
        var faculty = faculties.FirstOrDefault();
        if (faculty == null)
        {
            throw new UnauthorizedAccessException("This account is not a faculty member or does not have access.");
        }

        var course = await _unitOfWork.Repository<Course>().GetByIdAsync(courseId);
        if (course == null)
        {
            throw new KeyNotFoundException($"No course was found with ID {courseId}");
        }

        // Strict Check: Course AssignedFacultyId must match current faculty.Id
        if (course.AssignedFacultyId != faculty.Id)
        {
            throw new UnauthorizedAccessException($"You are not allowed to export grades for {course.Code} because you are not assigned to teach this course.");
        }

        await LogAuditAsync(facultyUserId, "FacultyCourseGrade", new { facultyUserId, courseId, courseCode = course.Code, format = format.ToString() });

        var headers = new[] { "Course Code", "Course Title", "Semester", "Student ID", "Student Name", "Grade", "Evaluation" };
        var meta = GetMeta(format);

        var (students, users) = await LoadCoursePeopleAsync(courseId);
        var semesters = (await _unitOfWork.Repository<Semester>().GetAllAsync()).ToDictionary(s => s.Id, s => s.Name);

        async IAsyncEnumerable<IEnumerable<object?>> GetRowsAsync()
        {
            int page = 1;
            int pageSize = 200;
            while (true)
            {
                var (items, total) = await _unitOfWork.Repository<Enrollment>().GetPagedAsync(page, pageSize, e => e.CourseId == courseId);
                var list = items.ToList();
                if (!list.Any()) break;

                foreach (var e in list)
                {
                    students.TryGetValue(e.StudentId, out var student);
                    AppUser? user = null;
                    if (student != null)
                    {
                        users.TryGetValue(student.UserId, out user);
                    }
                    semesters.TryGetValue(e.SemesterId, out var sName);

                    string eval = !e.Grade.HasValue ? "Not graded" : (e.Grade.Value >= 5.0 ? "Pass" : "Fail");

                    yield return new object?[]
                    {
                        course.Code,
                        course.Title,
                        sName ?? "N/A",
                        student?.StudentId ?? "N/A",
                        user != null ? $"{user.FirstName} {user.LastName}".Trim() : (student != null ? $"Student {student.StudentId}" : "N/A"),
                        e.Grade.HasValue ? e.Grade.Value.ToString("0.0") : "N/A",
                        eval
                    };
                }

                if (page * pageSize >= total) break;
                page++;
            }
        }

        byte[] bytes = format == ExportFormat.Excel
            ? await ExcelExporter.ExportAsync("ClassGrades", headers, GetRowsAsync())
            : await CsvExporter.ExportAsync(headers, GetRowsAsync());

        return new ExportResult
        {
            FileContents = bytes,
            ContentType = meta.ContentType,
            FileName = $"FacultyGrades_{course.Code}_{DateTime.Now:yyyyMMdd_HHmmss}{meta.Extension}"
        };
    }

    // ==========================================
    // 3. STUDENT EXPORTS (DATA OWNERSHIP ENFORCED)
    // ==========================================

    public async Task<ExportResult> ExportStudentGradesAsync(string studentUserId, ExportFormat format)
    {
        // Permission Check: Verify student identity
        var students = await _unitOfWork.Repository<Student>().FindAsync(s => s.UserId == studentUserId);
        var student = students.FirstOrDefault();
        if (student == null)
        {
            throw new UnauthorizedAccessException("This account is not a student, or no matching student profile was found.");
        }

        await LogAuditAsync(studentUserId, "StudentGrade", new { studentUserId, studentId = student.StudentId, format = format.ToString() });

        var enrollments = (await _unitOfWork.Repository<Enrollment>().FindAsync(e => e.StudentId == student.Id)).ToList();
        var courses = (await _unitOfWork.Repository<Course>().GetAllAsync()).ToDictionary(c => c.Id, c => c);
        var semesters = (await _unitOfWork.Repository<Semester>().GetAllAsync()).ToDictionary(s => s.Id, s => s.Name);
        var dept = await _unitOfWork.Repository<Department>().GetByIdAsync(student.DepartmentId);
        var user = (await _unitOfWork.Repository<AppUser>().FindAsync(u => u.Id == studentUserId)).FirstOrDefault();

        string studentName = user != null ? $"{user.FirstName} {user.LastName}".Trim() : $"Student {student.StudentId}";
        string deptName = dept?.Name ?? "General";

        // If PDF requested
        if (format == ExportFormat.Pdf)
        {
            var pdfItems = enrollments.Select(e =>
            {
                courses.TryGetValue(e.CourseId, out var c);
                semesters.TryGetValue(e.SemesterId, out var sName);
                return new StudentTranscriptItem(
                    c?.Code ?? "N/A",
                    c?.Title ?? "N/A",
                    c?.Credits ?? 0,
                    sName ?? "N/A",
                    e.Grade
                );
            }).ToList();

            byte[] pdfBytes = PdfExporter.GenerateStudentTranscript(student.StudentId, studentName, deptName, pdfItems);

            return new ExportResult
            {
                FileContents = pdfBytes,
                ContentType = "application/pdf",
                FileName = $"Transcript_{student.StudentId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
            };
        }

        // CSV or Excel
        var headers = new[] { "Course Code", "Course Title", "Credits", "Semester", "Grade", "Result" };
        var meta = GetMeta(format);

        async IAsyncEnumerable<IEnumerable<object?>> GetRowsAsync()
        {
            foreach (var e in enrollments)
            {
                courses.TryGetValue(e.CourseId, out var c);
                semesters.TryGetValue(e.SemesterId, out var sName);

                string eval = !e.Grade.HasValue ? "In Progress" : (e.Grade.Value >= 5.0 ? "Pass" : "Fail");

                yield return new object?[]
                {
                    c?.Code ?? "N/A",
                    c?.Title ?? "N/A",
                    c?.Credits ?? 0,
                    sName ?? "N/A",
                    e.Grade.HasValue ? e.Grade.Value.ToString("0.0") : "N/A",
                    eval
                };
            }
            await Task.CompletedTask;
        }

        byte[] bytes = format == ExportFormat.Excel
            ? await ExcelExporter.ExportAsync("MyGrades", headers, GetRowsAsync())
            : await CsvExporter.ExportAsync(headers, GetRowsAsync());

        return new ExportResult
        {
            FileContents = bytes,
            ContentType = meta.ContentType,
            FileName = $"Transcript_{student.StudentId}_{DateTime.Now:yyyyMMdd_HHmmss}{meta.Extension}"
        };
    }

    public async Task<ExportResult> ExportStudentEnrollmentsAsync(string studentUserId, ExportFormat format)
    {
        var students = await _unitOfWork.Repository<Student>().FindAsync(s => s.UserId == studentUserId);
        var student = students.FirstOrDefault();
        if (student == null)
        {
            throw new UnauthorizedAccessException("This account is not a student, or no matching student profile was found.");
        }

        await LogAuditAsync(studentUserId, "StudentEnrollment", new { studentUserId, studentId = student.StudentId, format = format.ToString() });

        var enrollments = (await _unitOfWork.Repository<Enrollment>().FindAsync(e => e.StudentId == student.Id)).ToList();
        var courses = (await _unitOfWork.Repository<Course>().GetAllAsync()).ToDictionary(c => c.Id, c => c);
        var semesters = (await _unitOfWork.Repository<Semester>().GetAllAsync()).ToDictionary(s => s.Id, s => s.Name);

        var headers = new[] { "Course Code", "Course Title", "Credits", "Semester", "Enrollment Date" };
        var meta = GetMeta(format);

        async IAsyncEnumerable<IEnumerable<object?>> GetRowsAsync()
        {
            foreach (var e in enrollments)
            {
                courses.TryGetValue(e.CourseId, out var c);
                semesters.TryGetValue(e.SemesterId, out var sName);

                yield return new object?[]
                {
                    c?.Code ?? "N/A",
                    c?.Title ?? "N/A",
                    c?.Credits ?? 0,
                    sName ?? "N/A",
                    e.EnrollmentDate.ToString("dd/MM/yyyy")
                };
            }
            await Task.CompletedTask;
        }

        byte[] bytes = format == ExportFormat.Excel
            ? await ExcelExporter.ExportAsync("MyEnrollments", headers, GetRowsAsync())
            : await CsvExporter.ExportAsync(headers, GetRowsAsync());

        return new ExportResult
        {
            FileContents = bytes,
            ContentType = meta.ContentType,
            FileName = $"MyEnrollments_{student.StudentId}_{DateTime.Now:yyyyMMdd_HHmmss}{meta.Extension}"
        };
    }
}

