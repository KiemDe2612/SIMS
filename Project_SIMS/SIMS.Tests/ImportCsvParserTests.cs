using FluentAssertions;
using SIMS.Application.Services.Import;

namespace SIMS.Tests;

[Trait("Category", "Unit")]
public class ImportCsvParserTests
{
    [Fact]
    public void Parse_QuotedFieldWithComma_KeepsCommaInsideField()
    {
        var records = CsvParser.Parse("a,\"Hanoi, Vietnam\",c\n");

        records.Should().ContainSingle().Which.Fields.Should().Equal("a", "Hanoi, Vietnam", "c");
    }

    [Fact]
    public void Parse_QuotedFieldWithEmbeddedNewline_KeepsNewlineAndCountsLines()
    {
        var records = CsvParser.Parse("id,address\n1,\"line one\nline two\"\n2,x\n");

        records.Should().HaveCount(3);
        records[1].Fields[1].Should().Be("line one\nline two");
        records[2].LineNumber.Should().Be(4, "the embedded newline occupies one extra line");
    }

    [Fact]
    public void Parse_DoubledQuotes_AreUnescaped()
    {
        var records = CsvParser.Parse("\"John \"\"The Expert\"\" Doe\",x\n");

        records[0].Fields[0].Should().Be("John \"The Expert\" Doe");
    }

    [Theory]
    [InlineData("a,b\r\nc,d\r\n")]
    [InlineData("a,b\nc,d\n")]
    [InlineData("a,b\rc,d\r")]
    [InlineData("a,b\n\n\nc,d")]
    public void Parse_AnyLineEnding_ReturnsTwoRecordsAndSkipsBlankLines(string text)
    {
        var records = CsvParser.Parse(text);

        records.Select(r => string.Join("|", r.Fields)).Should().Equal("a|b", "c|d");
    }

    [Fact]
    public async Task ReadRecordsAsync_FileStartingWithUtf8Bom_DoesNotLeakBomIntoFirstField()
    {
        var bytes = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(System.Text.Encoding.UTF8.GetBytes("StudentId,Name\nSE1,An\n")).ToArray();
        using var stream = new MemoryStream(bytes);

        var records = await CsvParser.ReadRecordsAsync(stream);

        records[0].Fields[0].Should().Be("StudentId");
    }

    [Fact]
    public void ParseDocument_UnterminatedQuote_DropsBrokenRecordAndReportsLineOfQuote()
    {
        var document = CsvParser.ParseDocument("a,b\nc,d\ne,\"f\ng,h\n");

        document.Records.Select(r => string.Join("|", r.Fields)).Should().Equal("a|b", "c|d");
        document.UnterminatedQuoteLine.Should().Be(3);
    }

    [Fact]
    public void ParseDocument_AllQuotesClosed_ReportsNoUnterminatedQuote()
    {
        var document = CsvParser.ParseDocument("a,\"b,c\"\n");

        document.Records.Should().ContainSingle();
        document.UnterminatedQuoteLine.Should().BeNull();
    }

    [Fact]
    public void Parse_EmptyTrailingField_IsKept()
    {
        var records = CsvParser.Parse("a,b,\n");

        records[0].Fields.Should().Equal("a", "b", "");
    }
}
