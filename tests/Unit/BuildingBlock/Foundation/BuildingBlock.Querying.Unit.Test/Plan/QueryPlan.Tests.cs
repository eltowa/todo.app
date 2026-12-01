namespace BuildingBlock.Querying.Unit.Test.Plan;

/// <summary>Tests for <see cref="QueryPlan{T}"/>.</summary>
public sealed class QueryPlanTests
{
    #region Defaults

    [Fact]
    public void NewPlan_ShouldHaveNoFilterAndEmptySorts()
    {
        var plan = new QueryPlan<Person>();

        plan.Filter.Should().BeNull();
        plan.Sorts.Should().BeEmpty();
        plan.Paging.Should().Be(PagingPlan.None);
        plan.IncludeTotalCount.Should().BeFalse();
    }

    #endregion

    #region Init

    [Fact]
    public void Plan_ShouldExposeConfiguredValues()
    {
        Expression<Func<Person, bool>> filter = x => x.Age >= 18;

        var plan = new QueryPlan<Person>
        {
            Filter = filter,
            Sorts = [new QuerySort<Person>(x => x.Age, Descending: true)],
            Paging = new PagingPlan.Offset(10, 5),
            IncludeTotalCount = true
        };

        plan.Filter.Should().BeSameAs(filter);
        plan.Sorts.Should().ContainSingle();
        plan.Paging.Should().Be(new PagingPlan.Offset(10, 5));
        plan.IncludeTotalCount.Should().BeTrue();
    }

    #endregion
}
