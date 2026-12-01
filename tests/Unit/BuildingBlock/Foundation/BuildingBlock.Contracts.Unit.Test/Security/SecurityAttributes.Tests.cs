using BuildingBlock.Contracts.Security;
using BuildingBlock.Contracts.Filtering;

namespace BuildingBlock.Contracts.Unit.Test.Security;

/// <summary>Tests for security attributes.</summary>
public sealed class SecurityAttributesTests
{
    #region FilterableAttribute

    [Fact]
    public void FilterableAttribute_Defaults_ShouldAllowEqOnly()
    {
        var attribute = new FilterableAttribute();

        attribute.Operators.Should().Be(FilterOperators.Eq);
    }

    [Fact]
    public void FilterableAttribute_ShouldAllowCustomOperators()
    {
        var attribute = new FilterableAttribute { Operators = FilterOperators.Eq | FilterOperators.Ne | FilterOperators.Gt };

        attribute.Operators.Should().Be(FilterOperators.Eq | FilterOperators.Ne | FilterOperators.Gt);
        attribute.Operators.HasFlag(FilterOperators.Eq).Should().BeTrue();
        attribute.Operators.HasFlag(FilterOperators.Ne).Should().BeTrue();
        attribute.Operators.HasFlag(FilterOperators.Gt).Should().BeTrue();
        attribute.Operators.HasFlag(FilterOperators.Lt).Should().BeFalse();
    }

    [Fact]
    public void FilterableAttribute_ShouldAllowAllOperators()
    {
        var attribute = new FilterableAttribute { Operators = FilterOperators.All };

        attribute.Operators.Should().Be(FilterOperators.All);
    }

    [Fact]
    public void FilterableAttribute_ShouldAllowNone()
    {
        var attribute = new FilterableAttribute { Operators = FilterOperators.None };

        attribute.Operators.Should().Be(FilterOperators.None);
    }

    #endregion

    #region SortableAttribute

    [Fact]
    public void SortableAttribute_ShouldBeCreatable()
    {
        var attribute = new SortableAttribute();

        attribute.Should().NotBeNull();
    }

    [Fact]
    public void SortableAttribute_ShouldBeInherited()
    {
        var attribute = (Attribute)new SortableAttribute();

        attribute.Should().BeAssignableTo<Attribute>();
    }

    #endregion

    #region SearchableAttribute

    [Fact]
    public void SearchableAttribute_ShouldBeCreatable()
    {
        var attribute = new SearchableAttribute();

        attribute.Should().NotBeNull();
    }

    #endregion

    #region QueryableAttribute

    [Fact]
    public void QueryableAttribute_ShouldBeCreatable()
    {
        var attribute = new QueryableAttribute();

        attribute.Should().NotBeNull();
    }

    #endregion

    #region HiddenAttribute

    [Fact]
    public void HiddenAttribute_ShouldBeCreatable()
    {
        var attribute = new HiddenAttribute();

        attribute.Should().NotBeNull();
    }

    #endregion

    #region QueryExposure

    [Fact]
    public void QueryExposure_DenyByDefault_ShouldBeZero()
    {
        ((int)QueryExposure.DenyByDefault).Should().Be(0);
    }

    [Fact]
    public void QueryExposure_AllowByDefault_ShouldBeOne()
    {
        ((int)QueryExposure.AllowByDefault).Should().Be(1);
    }

    #endregion
}