namespace BuildingBlock.Querying.Unit.Test.Plan;

/// <summary>Tests for <see cref="QueryPlanConstant"/>.</summary>
public sealed class QueryPlanConstantTests
{
    #region Constraints

    [Fact]
    public void Paging_MinPage_ShouldBeOne()
    {
        QueryPlanConstant.Constraints.Paging.MinPage.Should().Be(1);
    }

    #endregion

    #region Defaults

    [Fact]
    public void Defaults_ShouldHaveDocumentedValues()
    {
        QueryPlanConstant.Defaults.MaxPageSize.Should().Be(200);
        QueryPlanConstant.Defaults.ParameterName.Should().Be("x");
        QueryPlanConstant.Defaults.IncludeTotalCount.Should().BeTrue();
    }

    [Fact]
    public void Defaults_Paging_ShouldDelegateToPagingContract()
    {
        QueryPlanConstant.Defaults.Page.Should().Be(PagingConstant.Defaults.Page);
        QueryPlanConstant.Defaults.PageSize.Should().Be(PagingConstant.Defaults.PageSize);
    }

    #endregion
}
