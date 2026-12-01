namespace BuildingBlock.Querying.Unit.Test.Policy;

/// <summary>Tests for <see cref="QueryContextConstant"/>.</summary>
public sealed class QueryContextConstantTests
{
    #region Constraints

    [Fact]
    public void Role_Required_Error_ShouldHaveCorrectCode()
    {
        QueryContextConstant.Constraints.Role.Required.Error.Code
            .Should().Be("query.context.role.required");
    }

    [Fact]
    public void Role_Required_Error_ShouldHaveCorrectMessage()
    {
        QueryContextConstant.Constraints.Role.Required.Error.Message
            .Should().Be("A role must be a non-empty value.");
    }

    [Fact]
    public void Role_Required_Error_ShouldBeValidation()
    {
        QueryContextConstant.Constraints.Role.Required.Error.Type
            .Should().Be(ErrorType.Validation);
    }

    #endregion
}