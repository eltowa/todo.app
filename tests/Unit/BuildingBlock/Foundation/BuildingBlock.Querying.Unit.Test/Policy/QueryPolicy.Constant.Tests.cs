namespace BuildingBlock.Querying.Unit.Test.Policy;

/// <summary>Tests for <see cref="QueryPolicyConstant"/>.</summary>
public sealed class QueryPolicyConstantTests
{
    #region Constraints

    [Fact]
    public void MaxPageSize_Min_ShouldBeOne()
    {
        QueryPolicyConstant.Constraints.MaxPageSize.Min.Should().Be(1);
    }

    [Fact]
    public void DefaultPageSize_Min_ShouldBeOne()
    {
        QueryPolicyConstant.Constraints.DefaultPageSize.Min.Should().Be(1);
    }

    [Fact]
    public void MaxFilterDepth_Min_ShouldBeOne()
    {
        QueryPolicyConstant.Constraints.MaxFilterDepth.Min.Should().Be(1);
    }

    [Fact]
    public void MaxFilterConditions_Min_ShouldBeZero()
    {
        QueryPolicyConstant.Constraints.MaxFilterConditions.Min.Should().Be(0);
    }

    #endregion

    #region Defaults

    [Fact]
    public void Defaults_Exposure_ShouldBeDenyByDefault()
    {
        QueryPolicyConstant.Defaults.Exposure.Should().Be(QueryExposure.DenyByDefault);
    }

    [Fact]
    public void Defaults_DefaultPageSize_ShouldMatchPagingContract()
    {
        QueryPolicyConstant.Defaults.DefaultPageSize.Should().Be(PagingConstant.Defaults.PageSize);
    }

    [Fact]
    public void Defaults_MaxPageSize_ShouldMatchQueryPlanConstant()
    {
        QueryPolicyConstant.Defaults.MaxPageSize.Should().Be(QueryPlanConstant.Defaults.MaxPageSize);
    }

    [Fact]
    public void Defaults_MaxFilterDepth_ShouldBeFive()
    {
        QueryPolicyConstant.Defaults.MaxFilterDepth.Should().Be(5);
    }

    [Fact]
    public void Defaults_MaxFilterConditions_ShouldBeFifty()
    {
        QueryPolicyConstant.Defaults.MaxFilterConditions.Should().Be(50);
    }

    #endregion
}