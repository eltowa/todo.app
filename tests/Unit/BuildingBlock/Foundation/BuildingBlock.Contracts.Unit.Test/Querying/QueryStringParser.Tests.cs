namespace BuildingBlock.Contracts.Unit.Test;

/// <summary>Tests for <see cref="QueryStringParser"/>.</summary>
public sealed class QueryStringParserTests
{
    #region Paging

    [Fact]
    public void Parse_NoInput_ShouldReturnEmptyRequest()
    {
        var result = QueryStringParser.Parse(filter: null, orderBy: null, page: 1, pageSize: 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Filters.Should().BeEmpty();
        result.Value.Sorts.Should().BeEmpty();
        result.Value.Paging.Page.Should().Be(1);
        result.Value.Paging.PageSize.Should().Be(20);
    }

    [Fact]
    public void Parse_ShouldClampPaging()
    {
        var result = QueryStringParser.Parse(null, null, page: 0, pageSize: 10_000);

        result.Value.Paging.Page.Should().Be(1);
        result.Value.Paging.PageSize.Should().Be(PagedRequest.MaxPageSize);
    }

    #endregion

    #region Filters

    [Theory]
    [InlineData("name==ada", FilterOperator.Eq, "ada")]
    [InlineData("name!=ada", FilterOperator.Ne, "ada")]
    [InlineData("total>=10", FilterOperator.Gte, "10")]
    [InlineData("total>10", FilterOperator.Gt, "10")]
    [InlineData("total<=10", FilterOperator.Lte, "10")]
    [InlineData("total<10", FilterOperator.Lt, "10")]
    [InlineData("name@=a", FilterOperator.Contains, "a")]
    [InlineData("name^=a", FilterOperator.StartsWith, "a")]
    [InlineData("name$=a", FilterOperator.EndsWith, "a")]
    public void Parse_FilterOperator_ShouldMap(string filter, FilterOperator expected, string value)
    {
        var result = QueryStringParser.Parse(filter, null, 1, 20);

        var descriptor = result.Value.Filters.Should().ContainSingle().Which;
        descriptor.Field.Should().Be(filter[..filter.IndexOfAny(['=', '!', '>', '<', '@', '^', '$'])]);
        descriptor.Operator.Should().Be(expected);
        descriptor.Value.Should().Be(value);
    }

    [Fact]
    public void Parse_InOperator_ShouldCollectValues()
    {
        var result = QueryStringParser.Parse("status|=new|open", null, 1, 20);

        var descriptor = result.Value.Filters.Should().ContainSingle().Which;
        descriptor.Operator.Should().Be(FilterOperator.In);
        descriptor.Values.Should().Equal("new", "open");
    }

    [Fact]
    public void Parse_MultipleFilters_ShouldSplitOnCommas()
    {
        var result = QueryStringParser.Parse("name==ada,total>=10", null, 1, 20);

        result.Value.Filters.Should().HaveCount(2);
        result.Value.Filters[0].Field.Should().Be("name");
        result.Value.Filters[1].Field.Should().Be("total");
    }

    [Fact]
    public void Parse_QuotedComma_ShouldStayInOneFilter()
    {
        var result = QueryStringParser.Parse("name=='a,b'", null, 1, 20);

        var descriptor = result.Value.Filters.Should().ContainSingle().Which;
        descriptor.Value.Should().Be("a,b");
    }

    [Fact]
    public void Parse_NullChecks_ShouldMap()
    {
        var result = QueryStringParser.Parse("name==null,age!=null", null, 1, 20);

        result.Value.Filters[0].Operator.Should().Be(FilterOperator.IsNull);
        result.Value.Filters[1].Operator.Should().Be(FilterOperator.IsNotNull);
    }

    [Fact]
    public void Parse_ExplicitNullWords_ShouldMap()
    {
        var result = QueryStringParser.Parse("name isnull,age isnotnull", null, 1, 20);

        result.Value.Filters[0].Operator.Should().Be(FilterOperator.IsNull);
        result.Value.Filters[1].Operator.Should().Be(FilterOperator.IsNotNull);
    }

    [Fact]
    public void Parse_QuotedNull_ShouldBeLiteralText()
    {
        var result = QueryStringParser.Parse("name=='null'", null, 1, 20);

        result.Value.Filters[0].Operator.Should().Be(FilterOperator.Eq);
        result.Value.Filters[0].Value.Should().Be("null");
    }

    [Fact]
    public void Parse_DottedField_ShouldBeAccepted()
    {
        var result = QueryStringParser.Parse("address.city==paris", null, 1, 20);

        result.Value.Filters[0].Field.Should().Be("address.city");
    }

    [Fact]
    public void Parse_FlatAnd_ShouldStillPopulateDescriptors()
    {
        var request = QueryStringParser.Parse("age>=18,name==Ada", null, 1, 20).Value;

        request.Filters.Should().HaveCount(2);
        request.Filter.Should().NotBeNull();
    }

    [Fact]
    public void Parse_NoFilter_ShouldLeaveFilterNull()
    {
        var request = QueryStringParser.Parse(null, null, 1, 20).Value;

        request.Filter.Should().BeNull();
        request.Filters.Should().BeEmpty();
    }

    [Fact]
    public void Parse_OrFilter_ShouldPopulateFilterButNotDescriptors()
    {
        var request = QueryStringParser.Parse("name==ada or total>=10", null, 1, 20).Value;

        request.Filter.Should().NotBeNull();
        request.Filter.Should().BeOfType<FilterGroup>()
            .Which.Operator.Should().Be(FilterGroupOperator.Or);
        request.Filters.Should().BeEmpty();
    }

    [Fact]
    public void Parse_NotFilter_ShouldNotPopulateDescriptors()
    {
        var request = QueryStringParser.Parse("not name==ada", null, 1, 20).Value;

        request.Filter.Should().BeOfType<FilterNegation>();
        request.Filters.Should().BeEmpty();
    }

    #endregion

    #region Sorts

    [Fact]
    public void Parse_SortPrefixesAndSuffixes_ShouldMap()
    {
        var result = QueryStringParser.Parse(null, "name,-total,created asc,updated desc", 1, 20);

        result.Value.Sorts.Should().HaveCount(4);
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Ascending);
        result.Value.Sorts[1].Field.Should().Be("total");
        result.Value.Sorts[1].Direction.Should().Be(SortDirection.Descending);
        result.Value.Sorts[2].Direction.Should().Be(SortDirection.Ascending);
        result.Value.Sorts[3].Direction.Should().Be(SortDirection.Descending);
    }

    #endregion

    #region Errors

    [Fact]
    public void Parse_EmptyFilterClause_ShouldReturnError()
    {
        var result = QueryStringParser.Parse("name==ada,", null, 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_FieldWithoutOperator_ShouldCarryField()
    {
        var result = QueryStringParser.Parse("name", null, 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
        result.Errors[0].GetField().Should().Be("name");
    }

    [Fact]
    public void Parse_UnknownOperator_ShouldReturnError()
    {
        var result = QueryStringParser.Parse("name??ada", null, 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_InvalidFieldName_ShouldReturnError()
    {
        var result = QueryStringParser.Parse("1name==ada", null, 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_NullCheckWithValue_ShouldReturnError()
    {
        var result = QueryStringParser.Parse("name isnull extra", null, 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_InvalidSortField_ShouldReturnError()
    {
        var result = QueryStringParser.Parse(null, "1name", 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_sort");
    }

    [Fact]
    public void Parse_EmptySortClause_ShouldReturnError()
    {
        var result = QueryStringParser.Parse(null, "name,", 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_sort");
    }

    [Fact]
    public void Parse_FilterInvalid_ShouldNotEvaluateSorts()
    {
        var result = QueryStringParser.Parse("name", "1bad", 1, 20);

        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_LexError_ShouldSurfaceAsInvalidFilter()
    {
        var result = QueryStringParser.Parse("name eq 'unterminated", null, 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    #endregion

    #region Edge Cases

    [Fact]
    public void Parse_SortWithEmptyFieldAfterDirection_ShouldReturnError()
    {
        var result = QueryStringParser.Parse(null, "-,name", 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_sort");
    }

    [Fact]
    public void Parse_SortWithOnlyPrefix_ShouldReturnError()
    {
        var result = QueryStringParser.Parse(null, "-", 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_sort");
    }

    [Fact]
    public void Parse_SortWithOnlySuffix_ShouldParseAsFieldWithDefaultDirection()
    {
        var result = QueryStringParser.Parse(null, "asc", 1, 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Sorts.Should().ContainSingle();
        result.Value.Sorts[0].Field.Should().Be("asc");
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Ascending);
    }

    [Fact]
    public void Parse_FilterOrGroup_ShouldNotPopulateFlatDescriptors()
    {
        var request = QueryStringParser.Parse("a eq 1 or b eq 2", null, 1, 20).Value;

        request.Filter.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.Or);
        request.Filters.Should().BeEmpty();
    }

    [Fact]
    public void Parse_FilterNegation_ShouldNotPopulateFlatDescriptors()
    {
        var request = QueryStringParser.Parse("not a eq 1", null, 1, 20).Value;

        request.Filter.Should().BeOfType<FilterNegation>();
        request.Filters.Should().BeEmpty();
    }

    [Fact]
    public void Parse_FilterNestedAndInOr_ShouldNotPopulateFlatDescriptors()
    {
        var request = QueryStringParser.Parse("(a eq 1 and b eq 2) or c eq 3", null, 1, 20).Value;

        request.Filter.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.Or);
        request.Filters.Should().BeEmpty();
    }

    [Fact]
    public void Parse_FilterMixedWithAndOr_ShouldNotPopulateFlatDescriptors()
    {
        var request = QueryStringParser.Parse("a eq 1 or b eq 2 and c eq 3", null, 1, 20).Value;

        request.Filter.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.Or);
        request.Filters.Should().BeEmpty();
    }

    [Fact]
    public void Parse_QuotedCommaInSort_ShouldStayInOneClause()
    {
        var result = QueryStringParser.Parse(null, "'name,desc'", 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_sort");
    }

    [Fact]
    public void Parse_TrailingCommaInSort_ShouldReturnError()
    {
        var result = QueryStringParser.Parse(null, "name,", 1, 20);

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_sort");
    }

    [Fact]
    public void Parse_MultipleSpacesInSort_ShouldTrim()
    {
        var result = QueryStringParser.Parse(null, "name   desc  ,  age  asc", 1, 20);

        result.Value.Sorts.Should().HaveCount(2);
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Descending);
        result.Value.Sorts[1].Direction.Should().Be(SortDirection.Ascending);
    }

    [Fact]
    public void Parse_FilterWithQuotedValueContainingComma_ShouldParse()
    {
        var result = QueryStringParser.Parse("name=='a,b'", null, 1, 20);

        result.Value.Filters.Should().ContainSingle();
        result.Value.Filters[0].Value.Should().Be("a,b");
    }

    [Fact]
    public void Parse_FilterWithQuotedValueContainingPipe_ShouldParse()
    {
        var result = QueryStringParser.Parse("name=='a|b'", null, 1, 20);

        result.Value.Filters.Should().ContainSingle();
        result.Value.Filters[0].Value.Should().Be("a|b");
    }

    [Fact]
    public void Parse_FilterWithEscapedQuotes_ShouldUnescape()
    {
        var result = QueryStringParser.Parse("name eq 'it''s'", null, 1, 20);

        result.Value.Filters.Should().ContainSingle();
        result.Value.Filters[0].Value.Should().Be("it's");
    }

    [Fact]
    public void Parse_FlatAndFilter_ShouldPopulateFlatDescriptors()
    {
        var request = QueryStringParser.Parse("a eq 1 and b eq 2 and c eq 3", null, 1, 20).Value;

        request.Filters.Should().HaveCount(3);
        request.Filters[0].Field.Should().Be("a");
        request.Filters[1].Field.Should().Be("b");
        request.Filters[2].Field.Should().Be("c");
        request.Filter.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.And);
    }

    [Fact]
    public void Parse_SortWithOnlyField_ShouldDefaultToAscending()
    {
        var result = QueryStringParser.Parse(null, "name", 1, 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Sorts.Should().ContainSingle();
        result.Value.Sorts[0].Field.Should().Be("name");
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Ascending);
    }

    [Fact]
    public void Parse_SortWithSpaceAndSuffix_ShouldParse()
    {
        var result = QueryStringParser.Parse(null, "name asc", 1, 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Sorts.Should().ContainSingle();
        result.Value.Sorts[0].Field.Should().Be("name");
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Ascending);
    }

    [Fact]
    public void Parse_SortWithDescendingSuffix_ShouldParse()
    {
        var result = QueryStringParser.Parse(null, "name desc", 1, 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Sorts.Should().ContainSingle();
        result.Value.Sorts[0].Field.Should().Be("name");
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Descending);
    }

    [Fact]
    public void Parse_SortWithPrefixAndSpace_ShouldParse()
    {
        var result = QueryStringParser.Parse(null, "- name", 1, 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Sorts.Should().ContainSingle();
        result.Value.Sorts[0].Field.Should().Be("name");
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Descending);
    }

    [Fact]
    public void Parse_SortWithMultipleFieldsMixedSyntax_ShouldParseAll()
    {
        var result = QueryStringParser.Parse(null, "-created,name asc,updated desc", 1, 20);

        result.Value.Sorts.Should().HaveCount(3);
        result.Value.Sorts[0].Field.Should().Be("created");
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Descending);
        result.Value.Sorts[1].Field.Should().Be("name");
        result.Value.Sorts[1].Direction.Should().Be(SortDirection.Ascending);
        result.Value.Sorts[2].Field.Should().Be("updated");
        result.Value.Sorts[2].Direction.Should().Be(SortDirection.Descending);
    }

    [Fact]
    public void Parse_EmptyFilterWithSort_ShouldParseSort()
    {
        var result = QueryStringParser.Parse("", "name desc", 1, 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Filters.Should().BeEmpty();
        result.Value.Sorts.Should().ContainSingle();
    }

    [Fact]
    public void Parse_WhitespaceFilterWithSort_ShouldParseSort()
    {
        var result = QueryStringParser.Parse("   ", "name desc", 1, 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Filters.Should().BeEmpty();
        result.Value.Sorts.Should().ContainSingle();
    }

    [Fact]
    public void Parse_FilterWithNestedGroup_ShouldNotPopulateFlatDescriptors()
    {
        var request = QueryStringParser.Parse("(a eq 1 and b eq 2) and c eq 3", null, 1, 20).Value;

        request.Filter.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.And);
        request.Filters.Should().BeEmpty();
    }

    [Fact]
    public void Parse_FilterWithNegation_ShouldNotPopulateFlatDescriptors()
    {
        var request = QueryStringParser.Parse("not a eq 1 and b eq 2", null, 1, 20).Value;

        request.Filter.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.And);
        request.Filters.Should().BeEmpty();
    }

    [Fact]
    public void Parse_SortWithAscendingPrefix_ShouldParse()
    {
        var result = QueryStringParser.Parse(null, "+name", 1, 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Sorts.Should().ContainSingle();
        result.Value.Sorts[0].Field.Should().Be("name");
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Ascending);
    }

    [Fact]
    public void Parse_SortWithMultipleAscendingPrefix_ShouldParse()
    {
        var result = QueryStringParser.Parse(null, "+name,+age", 1, 20);

        result.IsSuccess.Should().BeTrue();
        result.Value.Sorts.Should().HaveCount(2);
        result.Value.Sorts[0].Field.Should().Be("name");
        result.Value.Sorts[0].Direction.Should().Be(SortDirection.Ascending);
        result.Value.Sorts[1].Field.Should().Be("age");
        result.Value.Sorts[1].Direction.Should().Be(SortDirection.Ascending);
    }

    #endregion
}
