using System.Net;
using System.Security.Cryptography;
using ClosedXML.Excel;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Domain.Interfaces;
using SIMS.Infrastructure.Exporters;
using SIMS.Persistence.Data;
using SIMS.Tests.Support;
using Xunit.Abstractions;

namespace SIMS.Tests;

/// <summary>
/// The files downloaded from /Students/Export match the data in the store.
/// The endpoint has no search or department filter, so both sides cover all students that are not deleted.
/// </summary>
[Trait("Category", "Integration")]
public class ExportIntegrityTests : IClassFixture<SimsWebApplicationFactory>
{
    private readonly SimsWebApplicationFactory _factory;
    private readonly ITestOutputHelper _output;

    public ExportIntegrityTests(SimsWebApplicationFactory factory, ITestOutputHelper output)
    {
        _factory = factory;
        _output = output;
    }

    [Fact]
    public async Task StudentsCsvExport_HasTheSameSha256AsTheContentBuiltFromTheStore()
    {
        var downloaded = await DownloadAsync("/Students/Export?format=csv");
        var (expected, rowCount) = await BuildCsvFromStoreAsync();

        var downloadedHash = Convert.ToHexString(SHA256.HashData(downloaded));
        var expectedHash = Convert.ToHexString(SHA256.HashData(expected));
        _output.WriteLine($"{rowCount} students, {downloaded.Length} bytes, SHA-256 {downloadedHash}");

        rowCount.Should().BeGreaterThanOrEqualTo(10, "the seeded students must be in the export");
        downloadedHash.Should().Be(expectedHash);
    }

    [Fact]
    public async Task StudentsExcelExport_NamesStartingWithFormulaCharacters_AreStoredAsText()
    {
        var students = new[]
        {
            (Id: "XF00001", FirstName: "=1+1"),
            (Id: "XF00002", FirstName: "+SUM(A1)"),
            (Id: "XF00003", FirstName: "-2+3"),
            (Id: "XF00004", FirstName: "@SUM(A1)")
        };
        await AddStudentsAsync(students);

        var bytes = await DownloadAsync("/Students/Export?format=xlsx");

        using var workbook = new XLWorkbook(new MemoryStream(bytes));
        var rows = workbook.Worksheet("Students").RowsUsed().Skip(1).ToList();
        foreach (var (id, firstName) in students)
        {
            var cell = rows.Single(r => r.Cell(1).GetString() == id).Cell(2);
            cell.HasFormula.Should().BeFalse($"the name of {id} must not become a formula");
            cell.DataType.Should().Be(XLDataType.Text);
            cell.GetString().Should().Be($"{firstName} Tester");
        }
    }

    private async Task<byte[]> DownloadAsync(string url)
    {
        using var client = _factory.CreateClientAs(AppRoles.Administrator, await SeedLookup.GetUserIdAsync(_factory, SeedLookup.AdminEmail));
        var response = await client.GetAsync(url);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return await response.Content.ReadAsByteArrayAsync();
    }

    /// <summary>Reads the repositories directly and lays the rows out as the export is specified (columns, date format).</summary>
    private async Task<(byte[] Bytes, int RowCount)> BuildCsvFromStoreAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var departments = (await store.Repository<Department>().GetAllAsync()).ToDictionary(d => d.Id, d => d.Name);
        var users = (await store.Repository<AppUser>().GetAllAsync()).ToDictionary(u => u.Id);
        var (students, total) = await store.Repository<Student>().GetPagedAsync(1, 10_000);

        var rows = students.Select(s =>
        {
            var user = users[s.UserId];
            return (IEnumerable<object?>)new object?[]
            {
                s.StudentId,
                $"{user.FirstName} {user.LastName}".Trim(),
                user.Email,
                s.DateOfBirth.ToString("dd/MM/yyyy"),
                s.Address,
                departments[s.DepartmentId],
                s.EnrollmentDate.ToString("dd/MM/yyyy")
            };
        }).ToList();

        var headers = new[] { "Student ID", "Full Name", "Email", "Date of Birth", "Address", "Department", "Enrollment Date" };
        var bytes = await CsvExporter.ExportAsync(headers, rows.ToAsyncEnumerableRows());
        return (bytes, total);
    }

    private async Task AddStudentsAsync(IEnumerable<(string Id, string FirstName)> students)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var department = db.Departments.First();
        foreach (var (id, firstName) in students)
        {
            var email = $"{id.ToLowerInvariant()}@test.local";
            var user = new AppUser { UserName = email, Email = email, FirstName = firstName, LastName = "Tester" };
            db.Users.Add(user);
            db.Students.Add(TestDataBuilder.Student().WithStudentId(id).WithUserId(user.Id).InDepartment(department.Id).Build());
        }
        await db.SaveChangesAsync();
    }
}

file static class AsyncRows
{
    public static async IAsyncEnumerable<IEnumerable<object?>> ToAsyncEnumerableRows(this IEnumerable<IEnumerable<object?>> rows)
    {
        foreach (var row in rows) yield return row;
        await Task.CompletedTask;
    }
}
