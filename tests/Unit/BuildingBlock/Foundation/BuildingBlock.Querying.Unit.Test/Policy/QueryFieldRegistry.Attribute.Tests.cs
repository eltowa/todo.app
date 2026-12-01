namespace BuildingBlock.Querying.Unit.Test.Policy;

/// <summary>Tests for the attribute-driven registration of <see cref="QueryFieldRegistry"/>.</summary>
public sealed class QueryFieldRegistryAttributeTests
{
    #region DenyByDefault

    [Fact]
    public void DenyByDefault_ExposesOnlyAttributedProperties()
    {
        var registry = new QueryFieldRegistry();

        registry.AddFromAttributes<Product>(QueryExposure.DenyByDefault);

        registry.Resolve(typeof(Product), "Id").IsSuccess.Should().BeTrue();
        registry.Resolve(typeof(Product), "Name").IsSuccess.Should().BeTrue();
        registry.Resolve(typeof(Product), "Price").IsSuccess.Should().BeTrue();
        registry.Resolve(typeof(Product), "InternalNote").IsFailure.Should().BeTrue();
        registry.Resolve(typeof(Product), "CostBasis").IsFailure.Should().BeTrue();
    }

    [Fact]
    public void DenyByDefault_MapsFilterOperatorsAndGrants()
    {
        var registry = new QueryFieldRegistry();

        registry.AddFromAttributes<Product>(QueryExposure.DenyByDefault);

        QueryField name = registry.Resolve(typeof(Product), "Name").Value;

        name.Filterable.Should().Be(
            FilterOperators.Eq | FilterOperators.Contains | FilterOperators.StartsWith);
        name.Sortable.Should().BeTrue();
        name.Searchable.Should().BeTrue();
    }

    #endregion

    #region AllowByDefault

    [Fact]
    public void AllowByDefault_ExposesUnattributedButNotHidden()
    {
        var registry = new QueryFieldRegistry();

        registry.AddFromAttributes<Product>(QueryExposure.AllowByDefault);

        registry.Resolve(typeof(Product), "Id").IsSuccess.Should().BeTrue();
        registry.Resolve(typeof(Product), "Name").IsSuccess.Should().BeTrue();
        registry.Resolve(typeof(Product), "Price").IsSuccess.Should().BeTrue();
        registry.Resolve(typeof(Product), "InternalNote").IsSuccess.Should().BeTrue();
        registry.Resolve(typeof(Product), "CostBasis").IsFailure.Should().BeTrue();
    }

    [Fact]
    public void AllowByDefault_UnattributedProperty_HasNoFilterOperators()
    {
        var registry = new QueryFieldRegistry();

        registry.AddFromAttributes<Product>(QueryExposure.AllowByDefault);

        QueryField note = registry.Resolve(typeof(Product), "InternalNote").Value;

        note.Filterable.Should().Be(FilterOperators.None);
        note.Sortable.Should().BeFalse();
        note.Searchable.Should().BeFalse();
    }

    #endregion

    #region Guard

    [Fact]
    public void NullEntityType_ShouldBeNoOp()
    {
        var registry = new QueryFieldRegistry();

        registry.AddFromAttributes(null!, QueryExposure.AllowByDefault);

        registry.Resolve(typeof(Product), "Id").IsFailure.Should().BeTrue();
    }

    #endregion
}
