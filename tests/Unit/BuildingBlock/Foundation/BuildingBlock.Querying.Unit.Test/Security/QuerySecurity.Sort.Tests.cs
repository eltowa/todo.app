namespace BuildingBlock.Querying.Unit.Test.Security;

/// <summary>Tests for <see cref="QuerySecurityGuard.Sorts"/>.</summary>
public sealed class QuerySecuritySortTests
{
    #region NullSorts

    [Fact]
    public void Sorts_NullSorts_ShouldBeNoOp()
    {
        var errors = new List<Error>();

        QuerySecurityGuard.Sorts(
            sorts: null,
            typeof(Person),
            registry: null,
            errors);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Sorts_EmptyList_ShouldBeNoOp()
    {
        var errors = new List<Error>();

        QuerySecurityGuard.Sorts(
            [],
            typeof(Person),
            registry: null,
            errors);

        errors.Should().BeEmpty();
    }

    #endregion

    #region SortDescriptor

    [Fact]
    public void Sorts_ValidSortableField_ShouldPass()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, FilterOperators.None, sortable: true);
        var errors = new List<Error>();
        var sorts = new[] { new SortDescriptor { Field = "age", Direction = SortDirection.Ascending } };

        QuerySecurityGuard.Sorts(sorts, typeof(Person), registry, errors);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Sorts_UnknownField_ShouldReportFieldError()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, sortable: true);
        var errors = new List<Error>();
        var sorts = new[] { new SortDescriptor { Field = "password", Direction = SortDirection.Ascending } };

        QuerySecurityGuard.Sorts(sorts, typeof(Person), registry, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.field.not_allowed");
    }

    [Fact]
    public void Sorts_NonSortableField_ShouldReportSortError()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, sortable: false);
        var errors = new List<Error>();
        var sorts = new[] { new SortDescriptor { Field = "age", Direction = SortDirection.Ascending } };

        QuerySecurityGuard.Sorts(sorts, typeof(Person), registry, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.sort.not_allowed");
    }

    [Fact]
    public void Sorts_ShouldMatchFieldCaseInsensitively()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, sortable: true);
        var errors = new List<Error>();
        var sorts = new[] { new SortDescriptor { Field = "AGE", Direction = SortDirection.Ascending } };

        QuerySecurityGuard.Sorts(sorts, typeof(Person), registry, errors);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Sorts_NullSortInList_ShouldSkip()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, sortable: true);
        var errors = new List<Error>();
        var sorts = new[] { new SortDescriptor { Field = "age", Direction = SortDirection.Ascending }, (SortDescriptor)null! };

        QuerySecurityGuard.Sorts(sorts, typeof(Person), registry, errors);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Sorts_MultipleValidSorts_ShouldPass()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, sortable: true);
        registry.Add<Person>("name", x => x.Name, sortable: true);
        var errors = new List<Error>();
        var sorts = new[]
        {
            new SortDescriptor { Field = "age", Direction = SortDirection.Ascending },
            new SortDescriptor { Field = "name", Direction = SortDirection.Descending }
        };

        QuerySecurityGuard.Sorts(sorts, typeof(Person), registry, errors);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Sorts_MixedValidAndInvalid_ShouldReportAllErrors()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, sortable: true);
        var errors = new List<Error>();
        var sorts = new[]
        {
            new SortDescriptor { Field = "age", Direction = SortDirection.Ascending },
            new SortDescriptor { Field = "password", Direction = SortDirection.Ascending },
            new SortDescriptor { Field = "name", Direction = SortDirection.Descending }
        };

        QuerySecurityGuard.Sorts(sorts, typeof(Person), registry, errors);

        errors.Should().HaveCount(2);
        errors.Should().Contain(e => e.Code == "query.security.field.not_allowed" && e.Message.Contains("password"));
        errors.Should().Contain(e => e.Code == "query.security.field.not_allowed" && e.Message.Contains("name"));
    }

    [Fact]
    public void Sorts_UnknownEntityType_ShouldReportFieldError()
    {
        var registry = new QueryFieldRegistry();
        registry.Add<Person>("age", x => x.Age, sortable: true);
        var errors = new List<Error>();
        var sorts = new[] { new SortDescriptor { Field = "age", Direction = SortDirection.Ascending } };

        QuerySecurityGuard.Sorts(sorts, typeof(Address), registry, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.field.not_allowed");
    }

    [Fact]
    public void Sorts_NoRegistry_ShouldReportFieldError()
    {
        var errors = new List<Error>();
        var sorts = new[] { new SortDescriptor { Field = "age", Direction = SortDirection.Ascending } };

        QuerySecurityGuard.Sorts(sorts, typeof(Person), registry: null, errors);

        errors.Should().ContainSingle()
            .Which.Code.Should().Be("query.security.field.not_allowed");
    }

    #endregion
}