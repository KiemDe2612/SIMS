using System.Diagnostics;
using System.Text;
using FluentAssertions;
using SIMS.Application.Services.Import;
using SIMS.Domain.Constants;
using SIMS.Domain.Entities;
using SIMS.Tests.Support;

namespace SIMS.Tests;

[Trait("Category", "Unit")]
public class ImportStudentServiceTests
{
    private const string Header = "StudentId,FirstName,LastName,Email,DateOfBirth,Address,DepartmentCode";

    private readonly FakeUnitOfWork _uow = new();
    private readonly StudentImportService _service;
    private readonly Department _seDepartment;

    public ImportStudentServiceTests()
    {
        _seDepartment = TestDataBuilder.Department().WithCode("SE").Build();
        _uow.InMemory<Department>().AddAsync(_seDepartment).Wait();
        _service = new StudentImportService(_uow);
    }

    private static MemoryStream Csv(params string[] lines) => new(new UTF8Encoding(false).GetBytes(string.Join("\n", lines) + "\n"));

    private static string Row(int n, string dob = "2003-05-10", string dept = "SE", string? id = null, string? email = null) =>
        $"{id ?? $"SE{10000 + n}"},First{n},Last{n},{email ?? $"se{10000 + n}@test.local"},{dob},Hanoi,{dept}";

    [Fact]
    public async Task ImportAsync_ValidRows_ImportsStudentsWithDepartmentAndAccount()
    {
        using var csv = Csv(Header, Row(1), Row(2));

        var result = await _service.ImportAsync(csv);

        result.Should().Be(result with { Total = 2, Imported = 2, Skipped = 0 });
        result.Errors.Should().BeEmpty();
        var students = _uow.InMemory<Student>().Items;
        students.Should().HaveCount(2);
        students.Should().OnlyContain(s => s.DepartmentId == _seDepartment.Id);
        _uow.InMemory<AppUser>().Items.Should().OnlyContain(u => u.PasswordHash == null, "imported accounts have no password");
        students[0].UserId.Should().Be(_uow.InMemory<AppUser>().Items[0].Id);
    }

    [Fact]
    public async Task ImportAsync_MissingColumn_ReturnsHeaderErrorAndImportsNothing()
    {
        using var csv = Csv("StudentId,FirstName", "SE10001,An");

        var result = await _service.ImportAsync(csv);

        result.Imported.Should().Be(0);
        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("Missing required column");
    }

    [Fact]
    public async Task ImportAsync_HeaderIsCaseInsensitiveAndColumnOrderDoesNotMatter()
    {
        using var csv = Csv("departmentcode,ADDRESS,dateofbirth,email,lastname,firstname,studentid", "SE,Hanoi,2003-05-10,a@test.local,Nguyen,An,SE10001");

        var result = await _service.ImportAsync(csv);

        result.Imported.Should().Be(1);
        _uow.InMemory<Student>().Items[0].StudentId.Should().Be("SE10001");
    }

    [Theory]
    [InlineData("10/05/2003", "must use the format")]
    [InlineData("2003-13-40", "must use the format")]
    [InlineData("2099-01-01", "not plausible")]
    [InlineData("1900-01-01", "not plausible")]
    public async Task ImportAsync_InvalidDateOfBirth_SkipsRowWithMessage(string dob, string expectedMessagePart)
    {
        using var csv = Csv(Header, Row(1, dob: dob));

        var result = await _service.ImportAsync(csv);

        result.Imported.Should().Be(0);
        result.Errors.Should().ContainSingle().Which.Message.Should().Contain(expectedMessagePart);
        result.Errors[0].RowNumber.Should().Be(2);
    }

    [Fact]
    public async Task ImportAsync_UnknownDepartment_SkipsRow()
    {
        using var csv = Csv(Header, Row(1, dept: "XX"));

        var result = await _service.ImportAsync(csv);

        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("Department 'XX' does not exist");
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("S1")]
    [InlineData("SE1")]
    public async Task ImportAsync_BadStudentIdFormat_SkipsRow(string badId)
    {
        using var csv = Csv(Header, Row(1, id: badId));

        var result = await _service.ImportAsync(csv);

        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("StudentId");
    }

    [Fact]
    public async Task ImportAsync_DuplicateStudentIdInsideFile_ImportsFirstAndReportsSecond()
    {
        using var csv = Csv(Header, Row(1, id: "SE10001"), Row(2, id: "SE10001"));

        var result = await _service.ImportAsync(csv);

        result.Imported.Should().Be(1);
        result.Errors.Should().ContainSingle().Which.RowNumber.Should().Be(3);
        result.Errors[0].Message.Should().Contain("more than once");
    }

    [Fact]
    public async Task ImportAsync_StudentIdAlreadyInDatabase_SkipsRow()
    {
        await _uow.InMemory<Student>().AddAsync(TestDataBuilder.Student().WithStudentId("SE10001").Build());
        using var csv = Csv(Header, Row(1, id: "se10001"));

        var result = await _service.ImportAsync(csv);

        result.Imported.Should().Be(0);
        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("already exists");
    }

    [Fact]
    public async Task ImportAsync_EmailAlreadyUsed_SkipsRow()
    {
        await _uow.InMemory<AppUser>().AddAsync(new AppUser { Email = "se10001@test.local", UserName = "se10001@test.local" });
        using var csv = Csv(Header, Row(1));

        var result = await _service.ImportAsync(csv);

        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("already used");
    }

    [Fact]
    public async Task ImportAsync_CollectsAllErrorsInsteadOfStoppingAtTheFirst()
    {
        using var csv = Csv(Header, Row(1, dob: "bad"), Row(2), Row(3, dept: "XX"), ",,,,,,");

        var result = await _service.ImportAsync(csv);

        result.Total.Should().Be(4);
        result.Imported.Should().Be(1);
        result.Skipped.Should().Be(3);
        result.Errors.Select(e => e.RowNumber).Distinct().Should().Equal(2, 4, 5);
        result.Errors.Count(e => e.RowNumber == 5).Should().BeGreaterThan(3, "an empty row reports every missing field");
    }

    [Theory]
    [InlineData("=HYPERLINK(\"http://evil\")")]
    [InlineData("+1+1")]
    [InlineData("-2+3")]
    [InlineData("@SUM(A1)")]
    public async Task ImportAsync_FormulaInTextFields_IsNeutralizedWithLeadingQuote(string formula)
    {
        var quoted = "\"" + formula.Replace("\"", "\"\"") + "\"";
        using var csv = Csv(Header, $"SE10001,{quoted},Last,a@test.local,2003-05-10,{quoted},SE");

        await _service.ImportAsync(csv);

        var user = _uow.InMemory<AppUser>().Items.Single();
        user.FirstName.Should().Be("'" + formula);
        _uow.InMemory<Student>().Items.Single().Address.Should().Be("'" + formula);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1000, 1)]
    [InlineData(1001, 2)]
    [InlineData(2500, 3)]
    public async Task ImportAsync_Rows_AreSavedInBatchesOfOneThousand(int rows, int expectedBatches)
    {
        using var csv = Csv(new[] { Header }.Concat(Enumerable.Range(1, rows).Select(i => Row(i))).ToArray());

        var result = await _service.ImportAsync(csv);

        result.Imported.Should().Be(rows);
        _uow.CompleteCallCount.Should().Be(expectedBatches);
        ImportConstants.BatchSize.Should().Be(1000);
    }

    [Fact]
    public async Task ImportAsync_TenThousandRows_FinishesWithinFiveSeconds()
    {
        using var csv = Csv(new[] { Header }.Concat(Enumerable.Range(1, 10_000).Select(i => Row(i))).ToArray());

        var watch = Stopwatch.StartNew();
        var result = await _service.ImportAsync(csv);
        watch.Stop();

        result.Imported.Should().Be(10_000);
        watch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task ImportAsync_UnterminatedQuote_ImportsEarlierRowsAndReportsTheLostRest()
    {
        var broken = "SE10002,First2,Last2,se10002@test.local,2003-05-10,\"Hanoi,SE";
        using var csv = Csv(Header, Row(1), broken, Row(3));

        var result = await _service.ImportAsync(csv);

        result.Imported.Should().Be(1);
        var error = result.Errors.Should().ContainSingle().Which;
        error.RowNumber.Should().Be(3);
        error.Message.Should().Contain("never closed");
    }

    [Fact]
    public async Task ImportAsync_UnterminatedQuoteInHeader_ReportsTheQuoteInsteadOfAnEmptyFile()
    {
        using var csv = Csv("\"StudentId,FirstName", Row(1));

        var result = await _service.ImportAsync(csv);

        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("never closed");
    }

    [Theory]
    [InlineData(Header, "SE10001,An,Le,an@test.local,2003-05-10,12 Tran Phu, Hanoi,SE")]
    [InlineData("StudentId,FirstName,LastName,Email,DateOfBirth,DepartmentCode,Address", "SE10001,An,Le,an@test.local,2003-05-10,SE,12 Tran Phu, Hanoi")]
    public async Task ImportAsync_UnquotedCommaAddsAValue_SkipsRowInsteadOfShiftingOrCuttingData(string header, string row)
    {
        using var csv = Csv(header, row);

        var result = await _service.ImportAsync(csv);

        result.Imported.Should().Be(0);
        result.Skipped.Should().Be(1);
        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("8 values").And.Contain("7 columns");
    }

    [Fact]
    public async Task ImportAsync_EmptyValuesAfterTheLastColumn_AreIgnored()
    {
        using var csv = Csv(Header, Row(1) + ",,");

        var result = await _service.ImportAsync(csv);

        result.Imported.Should().Be(1);
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task ImportAsync_EmptyFile_ReturnsError()
    {
        using var csv = new MemoryStream();

        var result = await _service.ImportAsync(csv);

        result.Errors.Should().ContainSingle().Which.Message.Should().Contain("empty");
    }
}
