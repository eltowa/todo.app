namespace BuildingBlock.Querying.Unit.Test.Security;

/// <summary>Tests for <see cref="QuerySecurityConstant"/>.</summary>
public sealed class QuerySecurityConstantTests
{
    #region Field

    [Fact]
    public void Field_NotAllowedCode_ShouldMatchRegistryConstant()
    {
        QuerySecurityConstant.Constraints.Field.NotAllowedCode
            .Should().Be(QueryFieldRegistryConstant.Constraints.Field.NotAllowedCode);
    }

    [Fact]
    public void Field_NotAllowed_ShouldReturnValidationError()
    {
        var error = QuerySecurityConstant.Constraints.Field.NotAllowed("age");

        error.Should().NotBeNull();
        error.Code.Should().Be("query.security.field.not_allowed");
        error.Message.Should().Contain("age");
        error.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public void Field_NotAllowed_WithNullField_ShouldReturnError()
    {
        var error = QuerySecurityConstant.Constraints.Field.NotAllowed(null);

        error.Code.Should().Be("query.security.field.not_allowed");
        error.Message.Should().Contain("not allowed");
    }

    #endregion

    #region Operator

    [Fact]
    public void Operator_NotAllowedCode_ShouldBeCorrect()
    {
        QuerySecurityConstant.Constraints.OperatorConstraint.NotAllowedCode
            .Should().Be("query.security.operator.not_allowed");
    }

    [Fact]
    public void Operator_NotAllowed_ShouldReturnValidationError()
    {
        var error = QuerySecurityConstant.Constraints.OperatorConstraint.NotAllowed("age", FilterOperator.Gte);

        error.Should().NotBeNull();
        error.Code.Should().Be("query.security.operator.not_allowed");
        error.Message.Should().Contain("Gte");
        error.Message.Should().Contain("age");
        error.Type.Should().Be(ErrorType.Validation);
    }

    #endregion

    #region Filter

    [Fact]
    public void Filter_TooDeepCode_ShouldBeCorrect()
    {
        QuerySecurityConstant.Constraints.Filter.TooDeepCode
            .Should().Be("query.security.filter.too_deep");
    }

    [Fact]
    public void Filter_TooDeep_ShouldReturnValidationError()
    {
        var error = QuerySecurityConstant.Constraints.Filter.TooDeep(6, 5);

        error.Should().NotBeNull();
        error.Code.Should().Be("query.security.filter.too_deep");
        error.Message.Should().Contain("6");
        error.Message.Should().Contain("5");
        error.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public void Filter_TooManyConditionsCode_ShouldBeCorrect()
    {
        QuerySecurityConstant.Constraints.Filter.TooManyConditionsCode
            .Should().Be("query.security.filter.too_many_conditions");
    }

    [Fact]
    public void Filter_TooManyConditions_ShouldReturnValidationError()
    {
        var error = QuerySecurityConstant.Constraints.Filter.TooManyConditions(51, 50);

        error.Should().NotBeNull();
        error.Code.Should().Be("query.security.filter.too_many_conditions");
        error.Message.Should().Contain("51");
        error.Message.Should().Contain("50");
        error.Type.Should().Be(ErrorType.Validation);
    }

    #endregion

    #region Sort

    [Fact]
    public void Sort_NotAllowedCode_ShouldBeCorrect()
    {
        QuerySecurityConstant.Constraints.Sort.NotAllowedCode
            .Should().Be("query.security.sort.not_allowed");
    }

    [Fact]
    public void Sort_NotAllowed_ShouldReturnValidationError()
    {
        var error = QuerySecurityConstant.Constraints.Sort.NotAllowed("name");

        error.Should().NotBeNull();
        error.Code.Should().Be("query.security.sort.not_allowed");
        error.Message.Should().Contain("name");
        error.Type.Should().Be(ErrorType.Validation);
    }

    #endregion
}