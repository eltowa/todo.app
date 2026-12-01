namespace BuildingBlock.Querying.Unit.Test.Plan;

/// <summary>Tests for <see cref="QuerySort{T}"/>.</summary>
public sealed class QuerySortTests
{
    #region State

    [Fact]
    public void QuerySort_ShouldExposeKeySelectorAndDirection()
    {
        var sort = new QuerySort<Person>(x => x.Age, Descending: true);

        sort.Descending.Should().BeTrue();
        sort.KeySelector.Compile()(People.Ada).Should().Be(People.Ada.Age);
    }

    [Fact]
    public void QuerySort_Ascending_ShouldReportFalse()
    {
        var sort = new QuerySort<Person>(x => x.Name, Descending: false);

        sort.Descending.Should().BeFalse();
        sort.KeySelector.Compile()(People.Grace).Should().Be(People.Grace.Name);
    }

    #endregion
}
