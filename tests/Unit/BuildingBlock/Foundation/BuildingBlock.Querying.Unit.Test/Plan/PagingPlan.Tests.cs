namespace BuildingBlock.Querying.Unit.Test.Plan;

/// <summary>Tests for <see cref="PagingPlan"/>.</summary>
public sealed class PagingPlanTests
{
    #region None

    [Fact]
    public void None_ShouldBeNoPaging()
    {
        PagingPlan.None.Should().BeOfType<PagingPlan.NoPaging>();
    }

    #endregion

    #region Offset

    [Fact]
    public void Offset_ShouldExposeSkipAndTake()
    {
        var paging = new PagingPlan.Offset(20, 10);

        paging.Skip.Should().Be(20);
        paging.Take.Should().Be(10);
    }

    [Fact]
    public void Offset_WithSameValues_ShouldBeEqual()
    {
        new PagingPlan.Offset(20, 10).Should().Be(new PagingPlan.Offset(20, 10));
    }

    #endregion
}
