using FluentAssertions;
using SIMS.Application.DTOs;

namespace SIMS.Tests;

[Trait("Category", "Unit")]
public class PagingRequestTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(1, 1)]
    [InlineData(7, 7)]
    public void PageRequest_Page_IsAtLeastOne(int requested, int expected)
    {
        new PageRequest(requested, 20).Page.Should().Be(expected);
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(-1, 20)]
    [InlineData(1, 1)]
    [InlineData(100, 100)]
    [InlineData(101, 100)]
    [InlineData(100000, 100)]
    public void PageRequest_PageSize_IsClampedBetweenOneAndOneHundred(int requested, int expected)
    {
        new PageRequest(1, requested).PageSize.Should().Be(expected);
    }

    [Fact]
    public void PageRequest_Skip_IsPreviousPagesTimesPageSize()
    {
        new PageRequest(3, 20).Skip.Should().Be(40);
    }

    [Theory]
    [InlineData(0, 20, 0, false)]
    [InlineData(41, 20, 3, true)]
    [InlineData(40, 20, 2, true)]
    [InlineData(20, 20, 1, false)]
    public void PagedResult_FirstPage_HasNextOnlyWhenThereAreMorePages(int total, int pageSize, int expectedPages, bool expectedHasNext)
    {
        var result = new PagedResult<int>(new[] { 1 }, 1, pageSize, total);

        result.TotalPages.Should().Be(expectedPages);
        result.HasPrevious.Should().BeFalse();
        result.HasNext.Should().Be(expectedHasNext);
    }

    [Fact]
    public void PagedResult_ItemNumbers_DescribeTheVisibleRange()
    {
        var result = new PagedResult<int>(new[] { 1, 2, 3 }, 3, 20, 43);

        result.FirstItemNumber.Should().Be(41);
        result.LastItemNumber.Should().Be(43);
    }

    [Fact]
    public void PagedResult_EmptyPage_HasZeroRange()
    {
        var result = new PagedResult<int>(Array.Empty<int>(), 9, 20, 43);

        result.FirstItemNumber.Should().Be(0);
        result.LastItemNumber.Should().Be(0);
        result.HasNext.Should().BeFalse();
    }
}
