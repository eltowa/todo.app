namespace BuildingBlock.Querying.Unit.Test.Policy;

/// <summary>Tests for <see cref="QueryFieldRegistryConstant"/>.</summary>
public sealed class QueryFieldRegistryConstantTests
{
    #region Constraints

    [Fact]
    public void Field_NotAllowedCode_ShouldBeCorrect()
    {
        QueryFieldRegistryConstant.Constraints.Field.NotAllowedCode
            .Should().Be("query.security.field.not_allowed");
    }

    [Fact]
    public void Field_NotAllowed_ShouldReturnValidationError()
    {
        var error = QueryFieldRegistryConstant.Constraints.Field.NotAllowed("age");

        error.Should().NotBeNull();
        error.Code.Should().Be("query.security.field.not_allowed");
        error.Message.Should().Contain("age");
        error.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public void Field_NotAllowed_WithNullField_ShouldReturnError()
    {
        var error = QueryFieldRegistryConstant.Constraints.Field.NotAllowed(null);

        error.Code.Should().Be("query.security.field.not_allowed");
        error.Message.Should().Contain("not allowed");
    }

    [Fact]
    public void Field_NotAllowed_ReusedBySecurityConstant_ShouldMatch()
    {
        QuerySecurityConstant.Constraints.Field.NotAllowedCode
            .Should().Be(QueryFieldRegistryConstant.Constraints.Field.NotAllowedCode);

        var registryError = QueryFieldRegistryConstant.Constraints.Field.NotAllowed("test");
        var securityError = QuerySecurityConstant.Constraints.Field.NotAllowed("test");

        registryError.Code.Should().Be(securityError.Code);
        registryError.Message.Should().Be(securityError.Message);
    }

    #endregion
}