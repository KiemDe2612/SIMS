using System.Diagnostics;
using System.Text;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SIMS.Application.Interfaces;
using SIMS.Application.Services.Import;
using SIMS.Domain.Entities;
using SIMS.Persistence.Data;
using SIMS.Persistence.Queries;
using SIMS.Tests.Support;
using Xunit.Abstractions;

namespace SIMS.Tests;

/// <summary>
/// Performance tests on 100,000 rows. Thresholds are deliberately generous so the tests never flake on a slow machine;
/// the real numbers are written to TestResults/performance.md.
/// </summary>
[Trait("Category", "Performance")]
public class PerformanceTests : IClassFixture<PerformanceTests.LargeDatabaseFixture>
{
    private readonly LargeDatabaseFixture _fixture;
    private readonly ITestOutputHelper _output;

    public PerformanceTests(LargeDatabaseFixture fixture, ITestOutputHelper output)
    {
        _fixture = fixture;
        _output = output;
    }

    private static double Measure(Action action)
    {
        action();
        var watch = Stopwatch.StartNew();
        action();
        watch.Stop();
        return watch.Elapsed.TotalMilliseconds;
    }

    [Fact]
    public void Lookup_ListVersusDictionaryVersusHashSet_For1000Lookups()
    {
        var ids = Enumerable.Range(1, 100_000).Select(i => $"LD{i:D5}").ToList();
        var students = ids.Select(id => new Student { StudentId = id }).ToList();
        var dictionary = students.ToDictionary(s => s.StudentId);
        var hashSet = ids.ToHashSet();
        var random = new Random(12345);
        var lookups = Enumerable.Range(0, 1000).Select(_ => ids[random.Next(ids.Count)]).ToList();

        var listMs = Measure(() => { foreach (var id in lookups) _ = students.FirstOrDefault(s => s.StudentId == id); });
        var dictionaryMs = Measure(() => { foreach (var id in lookups) _ = dictionary.TryGetValue(id, out _); });
        var hashSetMs = Measure(() => { foreach (var id in lookups) _ = hashSet.Contains(id); });

        PerformanceReport.Add("1,000 lookups in 100,000 items: List.FirstOrDefault", listMs, "O(n) per lookup");
        PerformanceReport.Add("1,000 lookups in 100,000 items: Dictionary", dictionaryMs, "O(1) per lookup");
        PerformanceReport.Add("1,000 lookups in 100,000 items: HashSet.Contains", hashSetMs, "O(1) per lookup");
        _output.WriteLine($"List {listMs:F1} ms, Dictionary {dictionaryMs:F2} ms, HashSet {hashSetMs:F2} ms");

        listMs.Should().BeLessThan(30_000);
        dictionaryMs.Should().BeLessThan(1_000);
        hashSetMs.Should().BeLessThan(1_000);
    }

    [Fact]
    public async Task StudentList_FirstPageAndLastPage_AreFast()
    {
        var service = new StudentQueryService(_fixture.Context);
        var first = await TimeAsync(() => service.GetPageAsync(new StudentListQuery(Page: 1, PageSize: 20)));
        var last = await TimeAsync(() => service.GetPageAsync(new StudentListQuery(Page: 500, PageSize: 20)));
        var search = await TimeAsync(() => service.GetPageAsync(new StudentListQuery(Search: "LD09999")));
        var byName = await TimeAsync(() => service.GetPageAsync(new StudentListQuery(Sort: "name_desc", Page: 3)));

        PerformanceReport.Add("Student list: first page (20 of 10,000)", first.Ms);
        PerformanceReport.Add("Student list: last page (page 500)", last.Ms);
        PerformanceReport.Add("Student list: search by id", search.Ms);
        PerformanceReport.Add("Student list: sort by name, page 3", byName.Ms);

        first.Result.TotalCount.Should().Be(10_000);
        last.Result.Items.Should().HaveCount(20);
        search.Result.Items.Should().ContainSingle();
        new[] { first.Ms, last.Ms, search.Ms, byName.Ms }.Should().OnlyContain(ms => ms < 5_000);
    }

    [Fact]
    public async Task CourseList_Page_IsFast()
    {
        var service = new CourseQueryService(_fixture.Context);

        var page = await TimeAsync(() => service.GetPageAsync(new CourseListQuery(Page: 2, PageSize: 20, Sort: "credits_desc")));

        PerformanceReport.Add("Course list: page 2 sorted by credits (of 500)", page.Ms);
        page.Result.TotalCount.Should().Be(500);
        page.Ms.Should().BeLessThan(5_000);
    }

    [Fact]
    public async Task Import_TenThousandStudents_IsMeasured()
    {
        var uow = new FakeUnitOfWork();
        await uow.InMemory<Department>().AddAsync(new Department { Code = "SE", Name = "SE" });
        var service = new StudentImportService(uow);
        var csv = new StringBuilder("StudentId,FirstName,LastName,Email,DateOfBirth,Address,DepartmentCode\n");
        for (var i = 1; i <= 10_000; i++) csv.Append($"SE{10000 + i},First{i},Last{i},se{10000 + i}@perf.local,2003-05-10,Hanoi,SE\n");
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv.ToString()));

        var watch = Stopwatch.StartNew();
        var result = await service.ImportAsync(stream);
        watch.Stop();

        PerformanceReport.Add("CSV import: 10,000 students (in-memory repositories)", watch.Elapsed.TotalMilliseconds, "validation + batching, no database");
        result.Imported.Should().Be(10_000);
        watch.Elapsed.TotalSeconds.Should().BeLessThan(5);
    }

    private static async Task<(PagedResultHolder<T> Result, double Ms)> TimeAsync<T>(Func<Task<SIMS.Application.DTOs.PagedResult<T>>> action)
    {
        await action(); // warm up the query plan
        var watch = Stopwatch.StartNew();
        var result = await action();
        watch.Stop();
        return (new PagedResultHolder<T>(result), watch.Elapsed.TotalMilliseconds);
    }

    public sealed class PagedResultHolder<T>
    {
        private readonly SIMS.Application.DTOs.PagedResult<T> _inner;
        public PagedResultHolder(SIMS.Application.DTOs.PagedResult<T> inner) => _inner = inner;
        public int TotalCount => _inner.TotalCount;
        public IReadOnlyList<T> Items => _inner.Items;
    }

    /// <summary>Creates the 10,000-student / 500-course / 100,000-enrollment database once for all performance tests.</summary>
    public sealed class LargeDatabaseFixture : IDisposable
    {
        private readonly SqliteConnection _connection = new("DataSource=:memory:");
        public ApplicationDbContext Context { get; }

        public LargeDatabaseFixture()
        {
            _connection.Open();
            Context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options);
            Context.Database.EnsureCreated();
            Context.Departments.AddRange(new Department { Code = "SE", Name = "SE" }, new Department { Code = "BA", Name = "BA" }, new Department { Code = "GD", Name = "GD" });
            Context.Semesters.AddRange(
                new Semester { Name = "Fall", StartDate = DateTime.Today, EndDate = DateTime.Today.AddMonths(4), IsActive = true },
                new Semester { Name = "Spring", StartDate = DateTime.Today.AddYears(-1), EndDate = DateTime.Today.AddMonths(-8) });
            Context.SaveChanges();
            LargeDatasetSeeder.SeedAsync(Context, new LargeDatasetOptions()).GetAwaiter().GetResult();
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}
