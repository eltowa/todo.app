namespace BuildingBlock.Querying.Unit.Test.Plan;

/// <summary>Tests for <see cref="SortDefinition"/>.</summary>
public sealed class SortDefinitionTests
{
    #region State

    [Fact]
    public void SortDefinition_ShouldExposeFieldAndDirection()
    {
        var definition = new SortDefinition("age", Descending: true);

        definition.Field.Should().Be("age");
        definition.Descending.Should().BeTrue();
    }

    [Fact]
    public void SortDefinition_WithSameValues_ShouldBeEqual()
    {
        new SortDefinition("name", false).Should().Be(new SortDefinition("name", false));
    }

    #endregion
}
