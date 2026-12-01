namespace BuildingBlock.Querying.Unit.Test.Policy;

/// <summary>Tests for <see cref="QueryField"/>.</summary>
public sealed class QueryFieldTests
{
    #region State

    [Fact]
    public void QueryField_ShouldExposeConstructorValues()
    {
        Expression<Func<Person, object>> accessor = x => x.Age;

        var field = new QueryField(
            "age",
            accessor,
            FilterOperators.Gte | FilterOperators.Lte,
            Sortable: true,
            Selectable: true,
            Searchable: false);

        field.Name.Should().Be("age");
        field.Accessor.Should().BeSameAs(accessor);
        field.Filterable.Should().Be(FilterOperators.Gte | FilterOperators.Lte);
        field.Sortable.Should().BeTrue();
        field.Selectable.Should().BeTrue();
        field.Searchable.Should().BeFalse();
    }

    #endregion
}
