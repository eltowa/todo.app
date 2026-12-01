namespace BuildingBlock.Querying.Unit.Test.Security;

/// <summary>Tests for <see cref="QuerySecurityGuard"/> helpers.</summary>
public sealed class QuerySecurityGuardTests
{
    #region Resolve

    [Fact]
    public void Resolve_RegisteredField_ShouldReturnSuccess()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age);

        var result = QuerySecurityGuardTests_Resolve(registry, typeof(Person), "age");

        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("age");
    }

    [Fact]
    public void Resolve_UnknownField_ShouldReturnFailure()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age);

        var result = QuerySecurityGuardTests_Resolve(registry, typeof(Person), "password");

        result.Should().NotBeNull();
        result!.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Resolve_NullRegistry_ShouldReturnNull()
    {
        var result = QuerySecurityGuardTests_Resolve(registry: null, typeof(Person), "age");

        result.Should().BeNull();
    }

    [Fact]
    public void Resolve_NullEntityType_ShouldReturnFailure()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age);

        var result = QuerySecurityGuardTests_Resolve(registry, entityType: null!, "age");

        result.Should().NotBeNull();
        result!.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Resolve_EmptyFieldName_ShouldReturnFailure()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age);

        var result = QuerySecurityGuardTests_Resolve(registry, typeof(Person), field: "");

        result.Should().NotBeNull();
        result!.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Resolve_WhitespaceFieldName_ShouldReturnFailure()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age);

        var result = QuerySecurityGuardTests_Resolve(registry, typeof(Person), field: "   ");

        result.Should().NotBeNull();
        result!.IsFailure.Should().BeTrue();
    }

    #endregion

    #region ToMask

    [Fact]
    public void ToMask_ValidOperator_ShouldReturnCorrectBit()
    {
        var mask = QuerySecurityGuardTests_ToMask(FilterOperator.Eq);

        mask.Should().Be(FilterOperators.Eq);
    }

    [Fact]
    public void ToMask_GteOperator_ShouldReturnCorrectBit()
    {
        var mask = QuerySecurityGuardTests_ToMask(FilterOperator.Gte);

        mask.Should().Be(FilterOperators.Gte);
    }

    [Fact]
    public void ToMask_UndefinedOperator_ShouldReturnNone()
    {
        var mask = QuerySecurityGuardTests_ToMask((FilterOperator)999);

        mask.Should().Be(FilterOperators.None);
    }

    #endregion

    #region Reflection helpers

    private static Result<QueryField>? QuerySecurityGuardTests_Resolve(
        QueryFieldRegistry? registry,
        Type? entityType,
        string? field)
        => typeof(QuerySecurityGuard).GetMethod("Resolve", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
            ?.Invoke(null, [registry, entityType, field]) as Result<QueryField>;

    private static FilterOperators QuerySecurityGuardTests_ToMask(FilterOperator @operator)
        => (FilterOperators)typeof(QuerySecurityGuard).GetMethod("ToMask", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
            ?.Invoke(null, [@operator])!;

    #endregion
}