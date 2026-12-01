namespace BuildingBlock.Querying.Unit.Test.Security;

/// <summary>Tests for <see cref="QuerySecurityGuard.Filter"/>.</summary>
public sealed class QuerySecurityFilterTests
{
    #region NullFilter

    [Fact]
    public void Filter_NullFilter_ShouldReturnZeroDepthAndConditions()
    {
        var errors = new List<Error>();

        var (depth, conditions) = QuerySecurityGuard.Filter(
            filter: null,
            typeof(Person),
            registry: null,
            errors);

        depth.Should().Be(0);
        conditions.Should().Be(0);
        errors.Should().BeEmpty();
    }

    #endregion

    #region Condition

    [Fact]
    public void Filter_Condition_ShouldReturnDepthOneAndOneCondition()
    {
        var errors = new List<Error>();
        var filter = new FilterCondition { Field = "age", Operator = FilterOperator.Eq, Value = "30" };

        var (depth, conditions) = QuerySecurityGuard.Filter(
            filter,
            typeof(Person),
            registry: null,
            errors);

        depth.Should().Be(1);
        conditions.Should().Be(1);
    }

    [Fact]
    public void Filter_Condition_WithUnknownField_ShouldReportFieldError()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age);
        var errors = new List<Error>();
        var filter = new FilterCondition { Field = "password", Operator = FilterOperator.Eq, Value = "x" };

        QuerySecurityGuard.Filter(filter, typeof(Person), registry, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.field.not_allowed");
    }

    [Fact]
    public void Filter_Condition_WithDisallowedOperator_ShouldReportOperatorError()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.Eq);
        var errors = new List<Error>();
        var filter = new FilterCondition { Field = "age", Operator = FilterOperator.Gte, Value = "30" };

        QuerySecurityGuard.Filter(filter, typeof(Person), registry, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.operator.not_allowed");
    }

    [Fact]
    public void Filter_Condition_WithAllowedOperator_ShouldReportNoError()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.Gte);
        var errors = new List<Error>();
        var filter = new FilterCondition { Field = "age", Operator = FilterOperator.Gte, Value = "30" };

        QuerySecurityGuard.Filter(filter, typeof(Person), registry, errors);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Filter_Condition_ShouldMatchFieldCaseInsensitively()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.Eq);
        var errors = new List<Error>();
        var filter = new FilterCondition { Field = "AGE", Operator = FilterOperator.Eq, Value = "30" };

        QuerySecurityGuard.Filter(filter, typeof(Person), registry, errors);

        errors.Should().BeEmpty();
    }

    #endregion

    #region Group

    [Fact]
    public void Filter_Group_ShouldSumConditionsAndTakeMaxDepthPlusOne()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.Eq);
        registry.Add<Person>("name", x => x.Name, FilterOperators.Eq);
        var errors = new List<Error>();
        var filter = new FilterGroup
        {
            Children =
            [
                new FilterCondition { Field = "age", Operator = FilterOperator.Eq, Value = "30" },
                new FilterCondition { Field = "name", Operator = FilterOperator.Eq, Value = "Ada" }
            ]
        };

        var (depth, conditions) = QuerySecurityGuard.Filter(filter, typeof(Person), registry, errors);

        depth.Should().Be(2);
        conditions.Should().Be(2);
    }

    [Fact]
    public void Filter_Group_WithNullChildren_ShouldReturnDepthOneZeroConditions()
    {
        var errors = new List<Error>();
        var filter = new FilterGroup { Children = null! };

        var (depth, conditions) = QuerySecurityGuard.Filter(filter, typeof(Person), registry: null, errors);

        depth.Should().Be(1);
        conditions.Should().Be(0);
    }

    [Fact]
    public void Filter_Group_WithEmptyChildren_ShouldReturnDepthOneZeroConditions()
    {
        var errors = new List<Error>();
        var filter = new FilterGroup { Children = [] };

        var (depth, conditions) = QuerySecurityGuard.Filter(filter, typeof(Person), registry: null, errors);

        depth.Should().Be(1);
        conditions.Should().Be(0);
    }

    [Fact]
    public void Filter_Group_Nested_ShouldComputeCorrectDepthAndConditions()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.Eq);
        var errors = new List<Error>();
        var filter = new FilterGroup
        {
            Children =
            [
                new FilterGroup
                {
                    Children =
                    [
                        new FilterCondition { Field = "age", Operator = FilterOperator.Eq, Value = "30" },
                        new FilterCondition { Field = "age", Operator = FilterOperator.Eq, Value = "31" }
                    ]
                },
                new FilterCondition { Field = "age", Operator = FilterOperator.Eq, Value = "32" }
            ]
        };

        var (depth, conditions) = QuerySecurityGuard.Filter(filter, typeof(Person), registry, errors);

        depth.Should().Be(3);
        conditions.Should().Be(3);
    }

    #endregion

    #region Negation

    [Fact]
    public void Filter_Negation_ShouldIncrementDepth()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.Eq);
        var errors = new List<Error>();
        var filter = new FilterNegation
        {
            Child = new FilterCondition { Field = "age", Operator = FilterOperator.Eq, Value = "30" }
        };

        var (depth, conditions) = QuerySecurityGuard.Filter(filter, typeof(Person), registry, errors);

        depth.Should().Be(2);
        conditions.Should().Be(1);
    }

    [Fact]
    public void Filter_Negation_Nested_ShouldIncrementDepthEachLevel()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.Eq);
        var errors = new List<Error>();
        var filter = new FilterNegation
        {
            Child = new FilterNegation
            {
                Child = new FilterCondition { Field = "age", Operator = FilterOperator.Eq, Value = "30" }
            }
        };

        var (depth, conditions) = QuerySecurityGuard.Filter(filter, typeof(Person), registry, errors);

        depth.Should().Be(3);
        conditions.Should().Be(1);
    }

    #endregion

    #region Mixed

    [Fact]
    public void Filter_ComplexTree_ShouldAggregateErrorsFromAllBranches()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.Eq);
        var errors = new List<Error>();
        var filter = new FilterGroup
        {
            Children =
            [
                new FilterCondition { Field = "age", Operator = FilterOperator.Gte, Value = "30" },
                new FilterCondition { Field = "unknown", Operator = FilterOperator.Eq, Value = "x" },
                new FilterNegation
                {
                    Child = new FilterCondition { Field = "age", Operator = FilterOperator.Lte, Value = "40" }
                }
            ]
        };

        QuerySecurityGuard.Filter(filter, typeof(Person), registry, errors);

        errors.Should().HaveCount(3);
        errors.Should().Contain(e => e.Code == "query.security.operator.not_allowed");
        errors.Should().Contain(e => e.Code == "query.security.field.not_allowed");
        errors.Should().Contain(e => e.Code == "query.security.operator.not_allowed");
    }

    [Fact]
    public void Filter_UnknownEntityType_ShouldReportFieldError()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.Eq);
        var errors = new List<Error>();
        var filter = new FilterCondition { Field = "age", Operator = FilterOperator.Eq, Value = "30" };

        QuerySecurityGuard.Filter(filter, typeof(Address), registry, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.field.not_allowed");
    }

    #endregion
}