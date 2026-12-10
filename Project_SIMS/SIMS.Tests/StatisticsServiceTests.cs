using System.Diagnostics;
using FluentAssertions;
using SIMS.Application.Services.Grading;
using SIMS.Application.Services.Strategies;
using SIMS.Domain.Entities;
using SIMS.Tests.Support;

namespace SIMS.Tests;

[Trait("Category", "Unit")]
public class StatisticsServiceTests
{
    private readonly FakeUnitOfWork _uow = new();
    private readonly Semester _semester = TestDataBuilder.Semester().Build();

    private (Student Student, AppUser User) AddStudent(string code, string first)
    {
        var user = new AppUser { UserName = code, FirstName = first, LastName = "Test" };
        _uow.InMemory<AppUser>().AddAsync(user).Wait();
        var student = TestDataBuilder.Student().WithStudentId(code).WithUserId(user.Id).Build();
        _uow.InMemory<Student>().AddAsync(student).Wait();
        return (student, user);
    }

    private Course AddCourse(string code, int credits)
    {
        var course = TestDataBuilder.Course().WithCode(code).WithCredits(credits).Build();
        _uow.InMemory<Course>().AddAsync(course).Wait();
        return course;
    }

    private void Enroll(Student student, Course course, double? grade) =>
        _uow.InMemory<Enrollment>().AddAsync(TestDataBuilder.Enrollment().For(student.Id, course.Id, _semester.Id).WithGrade(grade).Build()).Wait();

    public StatisticsServiceTests()
    {
        _uow.InMemory<Semester>().AddAsync(_semester).Wait();
    }

    [Fact]
    public async Task GetSemesterStatisticsAsync_RanksByGpaWithCompetitionRankingForTies()
    {
        // Ten-point scale, credit weighted. Math (3 credits) and Art (1 credit).
        //   S1: 9 * 3 and 7 * 1 => (27 + 7) / 4 = 8.5
        //   S2: 8.5 * 4 credits total (8.5 and 8.5) => 8.5   (tie with S1)
        //   S3: 6 and 6 => 6.0
        //   S4: ungraded only => not ranked
        var math = AddCourse("MATH1", 3);
        var art = AddCourse("ART1", 1);
        var s1 = AddStudent("SE00001", "One").Student;
        var s2 = AddStudent("SE00002", "Two").Student;
        var s3 = AddStudent("SE00003", "Three").Student;
        var s4 = AddStudent("SE00004", "Four").Student;
        Enroll(s1, math, 9); Enroll(s1, art, 7);
        Enroll(s2, math, 8.5); Enroll(s2, art, 8.5);
        Enroll(s3, math, 6); Enroll(s3, art, 6);
        Enroll(s4, math, null);
        var service = new AcademicStatisticsService(_uow);

        var result = await service.GetSemesterStatisticsAsync(_semester.Id, new TenPointStrategy(), topN: 10);

        result!.TopStudents.Select(s => (s.Rank, s.StudentCode, s.Gpa)).Should().Equal(
            (1, "SE00001", 8.5), (1, "SE00002", 8.5), (3, "SE00003", 6.0));
        result.TopStudents[0].StudentName.Should().Be("One Test");
        result.Summary.EnrolledCount.Should().Be(7);
        result.Summary.GradedCount.Should().Be(6);
    }

    [Fact]
    public async Task GetSemesterStatisticsAsync_TopN_LimitsTheRanking()
    {
        var course = AddCourse("MATH1", 3);
        for (var i = 1; i <= 5; i++) Enroll(AddStudent($"SE0000{i}", $"S{i}").Student, course, i);
        var service = new AcademicStatisticsService(_uow);

        var result = await service.GetSemesterStatisticsAsync(_semester.Id, new TenPointStrategy(), topN: 2);

        result!.TopStudents.Select(s => s.StudentCode).Should().Equal("SE00005", "SE00004");
    }

    [Fact]
    public async Task GetSemesterStatisticsAsync_DifferentScale_ChangesTheGpaValues()
    {
        var course = AddCourse("MATH1", 3);
        Enroll(AddStudent("SE00001", "One").Student, course, 9.0);
        var service = new AcademicStatisticsService(_uow);

        var ten = await service.GetSemesterStatisticsAsync(_semester.Id, new TenPointStrategy());
        var letter = await service.GetSemesterStatisticsAsync(_semester.Id, new LetterGradeStrategy());

        ten!.TopStudents[0].Gpa.Should().Be(9.0);
        letter!.TopStudents[0].Gpa.Should().Be(4.0);
        letter.ScaleName.Should().Contain("Letter");
    }

    [Fact]
    public async Task GetSemesterStatisticsAsync_EmptySemester_ReturnsEmptyRanking()
    {
        var service = new AcademicStatisticsService(_uow);

        var result = await service.GetSemesterStatisticsAsync(_semester.Id, new TenPointStrategy());

        result!.TopStudents.Should().BeEmpty();
        result.Summary.Average.Should().BeNull();
    }

    [Fact]
    public async Task GetSemesterStatisticsAsync_UnknownSemester_ReturnsNull()
    {
        var service = new AcademicStatisticsService(_uow);

        (await service.GetSemesterStatisticsAsync(Guid.NewGuid(), new TenPointStrategy())).Should().BeNull();
    }

    [Fact]
    public async Task GetCourseStatisticsAsync_FiltersBySemester()
    {
        var course = AddCourse("MATH1", 3);
        var other = TestDataBuilder.Semester().WithName("Spring").Build();
        await _uow.InMemory<Semester>().AddAsync(other);
        var student = AddStudent("SE00001", "One").Student;
        Enroll(student, course, 9);
        await _uow.InMemory<Enrollment>().AddAsync(TestDataBuilder.Enrollment().For(student.Id, course.Id, other.Id).WithGrade(3).Build());
        var service = new AcademicStatisticsService(_uow);

        var all = await service.GetCourseStatisticsAsync(course.Id);
        var fall = await service.GetCourseStatisticsAsync(course.Id, _semester.Id);

        all!.Summary.GradedCount.Should().Be(2);
        fall!.Summary.GradedCount.Should().Be(1);
        fall.Summary.Average.Should().Be(9);
    }

    [Fact]
    public async Task GetSemesterStatisticsAsync_MatchesNaiveImplementationOnA1000RowSample()
    {
        var random = new Random(12345);
        var courses = Enumerable.Range(1, 20).Select(i => AddCourse($"C{i:D2}", 1 + i % 4)).ToList();
        var students = Enumerable.Range(1, 100).Select(i => AddStudent($"SE{i:D5}", $"S{i}").Student).ToList();
        var rows = new List<(Student Student, Course Course, double? Grade)>();
        for (var i = 0; i < 1000; i++)
        {
            var student = students[i % students.Count];
            var course = courses[(i / students.Count + i) % courses.Count];
            var grade = random.NextDouble() < 0.8 ? Math.Round(random.NextDouble() * 10, 1) : (double?)null;
            rows.Add((student, course, grade));
            Enroll(student, course, grade);
        }
        var strategy = new TenPointStrategy();

        var result = await new AcademicStatisticsService(_uow).GetSemesterStatisticsAsync(_semester.Id, strategy, topN: 100);

        // Naive reference: per student, filter all rows again (O(n * s)).
        var expected = students
            .Select(s => (s.StudentId, Gpa: strategy.CalculateGpa(rows.Where(r => r.Student.Id == s.Id && r.Grade.HasValue)
                .Select(r => new SIMS.Application.Interfaces.GradeItem(r.Course.Code, r.Course.Title, r.Course.Credits, _semester.Id, r.Grade)))))
            .Where(x => rows.Any(r => r.Student.StudentId == x.StudentId && r.Grade.HasValue))
            .OrderByDescending(x => x.Gpa).ThenBy(x => x.StudentId, StringComparer.Ordinal)
            .ToList();
        result!.TopStudents.Select(t => (t.StudentCode, t.Gpa)).Should().Equal(expected);
        result.Summary.Average.Should().Be(Math.Round(rows.Where(r => r.Grade.HasValue).Average(r => r.Grade!.Value), 2));
    }

    [Fact]
    public async Task GetSemesterStatisticsAsync_HundredThousandEnrollments_FinishesWithinGenerousLimit()
    {
        var random = new Random(12345);
        var courses = Enumerable.Range(1, 500).Select(i => TestDataBuilder.Course().WithCode($"LC{i:D3}").WithCredits(2 + i % 3).Build()).ToList();
        var students = Enumerable.Range(1, 10_000).Select(i => TestDataBuilder.Student().WithStudentId($"LD{i:D5}").WithUserId($"u{i}").Build()).ToList();
        await _uow.InMemory<Course>().AddRangeAsync(courses);
        await _uow.InMemory<Student>().AddRangeAsync(students);
        var enrollments = new List<Enrollment>(100_000);
        foreach (var student in students)
        {
            for (var k = 0; k < 10; k++)
            {
                enrollments.Add(TestDataBuilder.Enrollment().For(student.Id, courses[(student.StudentId.GetHashCode() & 0x7fffffff) % 490 + k].Id, _semester.Id)
                    .WithGrade(random.NextDouble() < 0.85 ? random.Next(0, 101) / 10.0 : null).Build());
            }
        }
        await _uow.InMemory<Enrollment>().AddRangeAsync(enrollments);

        var watch = Stopwatch.StartNew();
        var result = await new AcademicStatisticsService(_uow).GetSemesterStatisticsAsync(_semester.Id, new TenPointStrategy(), topN: 10);
        watch.Stop();

        PerformanceReport.Add("Semester statistics + top 10 ranking: 100,000 enrollments (in-memory repositories)", watch.Elapsed.TotalMilliseconds, "single pass, O(E + S log S)");
        result!.Summary.EnrolledCount.Should().Be(100_000);
        result.TopStudents.Should().HaveCount(10);
        watch.Elapsed.TotalSeconds.Should().BeLessThan(15);
    }
}
