namespace BuildingBlock.Querying.Unit.Test.Security;

/// <summary>Tests for <see cref="QuerySecurityGuard.Caps"/>.</summary>
public sealed class QuerySecurityCapsTests
{
    #region Depth

    [Fact]
    public void Caps_DepthExceedsMax_ShouldReportTooDeepError()
    {
        var policy = new QueryPolicy { MaxFilterDepth = 2 };
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 3, conditions: 1, policy, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.filter.too_deep");
    }

    [Fact]
    public void Caps_DepthEqualsMax_ShouldNotReportError()
    {
        var policy = new QueryPolicy { MaxFilterDepth = 3 };
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 3, conditions: 1, policy, errors);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Caps_DepthBelowMax_ShouldNotReportError()
    {
        var policy = new QueryPolicy { MaxFilterDepth = 5 };
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 2, conditions: 1, policy, errors);

        errors.Should().BeEmpty();
    }

    #endregion

    #region Conditions

    [Fact]
    public void Caps_ConditionsExceedMax_ShouldReportTooManyConditionsError()
    {
        var policy = new QueryPolicy { MaxFilterConditions = 2 };
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 1, conditions: 3, policy, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.filter.too_many_conditions");
    }

    [Fact]
    public void Caps_ConditionsEqualMax_ShouldNotReportError()
    {
        var policy = new QueryPolicy { MaxFilterConditions = 3 };
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 1, conditions: 3, policy, errors);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Caps_ConditionsBelowMax_ShouldNotReportError()
    {
        var policy = new QueryPolicy { MaxFilterConditions = 50 };
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 1, conditions: 10, policy, errors);

        errors.Should().BeEmpty();
    }

    #endregion

    #region Combined

    [Fact]
    public void Caps_BothDepthAndConditionsExceed_ShouldReportBothErrors()
    {
        var policy = new QueryPolicy { MaxFilterDepth = 2, MaxFilterConditions = 2 };
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 3, conditions: 3, policy, errors);

        errors.Should().HaveCount(2);
        errors.Should().Contain(e => e.Code == "query.security.filter.too_deep");
        errors.Should().Contain(e => e.Code == "query.security.filter.too_many_conditions");
    }

    [Fact]
    public void Caps_DefaultPolicy_ShouldUseDocumentedDefaults()
    {
        var policy = new QueryPolicy();
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 5, conditions: 50, policy, errors);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Caps_DefaultPolicy_DepthExceedsDefault_ShouldFail()
    {
        var policy = new QueryPolicy();
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 6, conditions: 10, policy, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.filter.too_deep");
    }

    [Fact]
    public void Caps_DefaultPolicy_ConditionsExceedDefault_ShouldFail()
    {
        var policy = new QueryPolicy();
        var errors = new List<Error>();

        QuerySecurityGuard.Caps(depth: 3, conditions: 51, policy, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.filter.too_many_conditions");
    }

    #endregion
}