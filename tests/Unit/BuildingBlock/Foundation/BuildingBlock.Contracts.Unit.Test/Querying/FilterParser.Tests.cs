namespace BuildingBlock.Contracts.Unit.Test;

/// <summary>Tests for <see cref="FilterParser"/>.</summary>
public sealed class FilterParserTests
{
    #region Precedence

    [Fact]
    public void Parse_AndOrPrecedence_AndBindsTighterThanOr()
    {
        var node = FilterParser.Parse("a eq 1 or b eq 2 and c eq 3").Value;

        var or = node.Should().BeOfType<FilterGroup>().Which;
        or.Operator.Should().Be(FilterGroupOperator.Or);
        or.Children[1].Should().BeOfType<FilterGroup>()
            .Which.Operator.Should().Be(FilterGroupOperator.And);
    }

    [Fact]
    public void Parse_Parentheses_OverridePrecedence()
    {
        var node = FilterParser.Parse("(a eq 1 or b eq 2) and c eq 3").Value;

        node.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.And);
    }

    [Fact]
    public void Parse_SingleCondition_ShouldNotWrapInGroup()
    {
        var node = FilterParser.Parse("a eq 1").Value;

        node.Should().BeOfType<FilterCondition>().Which.Field.Should().Be("a");
    }

    [Fact]
    public void Parse_CommaAsAnd_ShouldBuildAndGroup()
    {
        var node = FilterParser.Parse("a eq 1,b eq 2").Value;

        node.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.And);
    }

    #endregion

    #region Negation

    [Fact]
    public void Parse_Not_ShouldWrapInNegation()
    {
        var node = FilterParser.Parse("not a eq 1").Value;

        node.Should().BeOfType<FilterNegation>()
            .Which.Child.Should().BeOfType<FilterCondition>();
    }

    [Fact]
    public void Parse_NotParenthesised_ShouldNegateGroup()
    {
        var node = FilterParser.Parse("not (a eq 1 or b eq 2)").Value;

        node.Should().BeOfType<FilterNegation>()
            .Which.Child.Should().BeOfType<FilterGroup>()
            .Which.Operator.Should().Be(FilterGroupOperator.Or);
    }

    #endregion

    #region Conditions

    [Theory]
    [InlineData("a==1", FilterOperator.Eq, "1")]
    [InlineData("a!=1", FilterOperator.Ne, "1")]
    [InlineData("a<>1", FilterOperator.Ne, "1")]
    [InlineData("a>1", FilterOperator.Gt, "1")]
    [InlineData("a>=1", FilterOperator.Gte, "1")]
    [InlineData("a<1", FilterOperator.Lt, "1")]
    [InlineData("a<=1", FilterOperator.Lte, "1")]
    [InlineData("a@=1", FilterOperator.Contains, "1")]
    [InlineData("a^=1", FilterOperator.StartsWith, "1")]
    [InlineData("a$=1", FilterOperator.EndsWith, "1")]
    public void Parse_SymbolOperator_ShouldMap(string text, FilterOperator expected, string value)
    {
        var node = FilterParser.Parse(text).Value;

        var condition = node.Should().BeOfType<FilterCondition>().Which;
        condition.Operator.Should().Be(expected);
        condition.Value.Should().Be(value);
        condition.CaseInsensitive.Should().BeFalse();
    }

    [Theory]
    [InlineData("a eq 1", FilterOperator.Eq)]
    [InlineData("a neq 1", FilterOperator.Ne)]
    [InlineData("a gt 1", FilterOperator.Gt)]
    [InlineData("a gte 1", FilterOperator.Gte)]
    [InlineData("a lt 1", FilterOperator.Lt)]
    [InlineData("a lte 1", FilterOperator.Lte)]
    [InlineData("a contains 1", FilterOperator.Contains)]
    [InlineData("a startswith 1", FilterOperator.StartsWith)]
    [InlineData("a endswith 1", FilterOperator.EndsWith)]
    public void Parse_WordOperator_ShouldMap(string text, FilterOperator expected)
    {
        var node = FilterParser.Parse(text).Value;

        node.Should().BeOfType<FilterCondition>().Which.Operator.Should().Be(expected);
    }

    [Theory]
    [InlineData("a ieq 1", FilterOperator.Eq)]
    [InlineData("a ineq 1", FilterOperator.Ne)]
    [InlineData("a igt 1", FilterOperator.Gt)]
    [InlineData("a igte 1", FilterOperator.Gte)]
    [InlineData("a ilt 1", FilterOperator.Lt)]
    [InlineData("a ilte 1", FilterOperator.Lte)]
    [InlineData("a icontains 1", FilterOperator.Contains)]
    [InlineData("a istartswith 1", FilterOperator.StartsWith)]
    [InlineData("a iendswith 1", FilterOperator.EndsWith)]
    public void Parse_CaseInsensitiveAlias_ShouldFlag(string text, FilterOperator expected)
    {
        var node = FilterParser.Parse(text).Value;

        var condition = node.Should().BeOfType<FilterCondition>().Which;
        condition.Operator.Should().Be(expected);
        condition.CaseInsensitive.Should().BeTrue();
    }

    [Fact]
    public void Parse_Between_ShouldCollectBounds()
    {
        var node = FilterParser.Parse("age between 1 and 5").Value;

        var condition = node.Should().BeOfType<FilterCondition>().Which;
        condition.Operator.Should().Be(FilterOperator.Between);
        condition.Values.Should().Equal("1", "5");
    }

    [Fact]
    public void Parse_InList_ShouldCollectValues()
    {
        var node = FilterParser.Parse("status in (a, b)").Value;

        var condition = node.Should().BeOfType<FilterCondition>().Which;
        condition.Operator.Should().Be(FilterOperator.In);
        condition.Values.Should().Equal("a", "b");
    }

    [Fact]
    public void Parse_NotInList_ShouldMap()
    {
        var node = FilterParser.Parse("status notin (a, b)").Value;

        var condition = node.Should().BeOfType<FilterCondition>().Which;
        condition.Operator.Should().Be(FilterOperator.NotIn);
        condition.Values.Should().Equal("a", "b");
    }

    [Fact]
    public void Parse_PipeIn_ShouldSplitValues()
    {
        var node = FilterParser.Parse("status|=new|open").Value;

        var condition = node.Should().BeOfType<FilterCondition>().Which;
        condition.Operator.Should().Be(FilterOperator.In);
        condition.Values.Should().Equal("new", "open");
    }

    [Fact]
    public void Parse_PipeInWithQuotedValues_ShouldSplitValues()
    {
        var node = FilterParser.Parse("status|='new'|'open'").Value;

        var condition = node.Should().BeOfType<FilterCondition>().Which;
        condition.Operator.Should().Be(FilterOperator.In);
        condition.Values.Should().Equal("new", "open");
    }

    [Fact]
    public void Parse_PipeInWithMixedValues_ShouldSplitValues()
    {
        var node = FilterParser.Parse("status|=new|'open'").Value;

        var condition = node.Should().BeOfType<FilterCondition>().Which;
        condition.Operator.Should().Be(FilterOperator.In);
        condition.Values.Should().Equal("new", "open");
    }

    [Fact]
    public void Parse_IsNull_ShouldMap()
    {
        var node = FilterParser.Parse("name isnull").Value;

        node.Should().BeOfType<FilterCondition>().Which.Operator.Should().Be(FilterOperator.IsNull);
    }

    [Fact]
    public void Parse_IsNotNull_ShouldMap()
    {
        var node = FilterParser.Parse("name isnotnull").Value;

        node.Should().BeOfType<FilterCondition>().Which.Operator.Should().Be(FilterOperator.IsNotNull);
    }

    [Fact]
    public void Parse_UnquotedNullEquals_ShouldBecomeIsNull()
    {
        var node = FilterParser.Parse("name==null").Value;

        node.Should().BeOfType<FilterCondition>().Which.Operator.Should().Be(FilterOperator.IsNull);
    }

    [Fact]
    public void Parse_UnquotedNullNotEquals_ShouldBecomeIsNotNull()
    {
        var node = FilterParser.Parse("name!=null").Value;

        node.Should().BeOfType<FilterCondition>().Which.Operator.Should().Be(FilterOperator.IsNotNull);
    }

    [Fact]
    public void Parse_QuotedNull_ShouldBeLiteral()
    {
        var node = FilterParser.Parse("name=='null'").Value;

        var condition = node.Should().BeOfType<FilterCondition>().Which;
        condition.Operator.Should().Be(FilterOperator.Eq);
        condition.Value.Should().Be("null");
    }

    [Fact]
    public void Parse_QuotedValue_ShouldKeepText()
    {
        var node = FilterParser.Parse("name=='a,b'").Value;

        node.Should().BeOfType<FilterCondition>().Which.Value.Should().Be("a,b");
    }

    [Fact]
    public void Parse_DottedField_ShouldBeAccepted()
    {
        var node = FilterParser.Parse("address.city==paris").Value;

        node.Should().BeOfType<FilterCondition>().Which.Field.Should().Be("address.city");
    }

    #endregion

    #region Errors

    [Theory]
    [InlineData("(a eq 1")]
    [InlineData("a eq")]
    [InlineData("and b eq 2")]
    [InlineData("")]
    public void Parse_Malformed_ShouldFailNotThrow(string text)
    {
        var act = () => FilterParser.Parse(text);

        act.Should().NotThrow();
        act().IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Parse_InvalidField_ShouldFail()
    {
        var result = FilterParser.Parse("1name==ada");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_FieldWithoutOperator_ShouldFail()
    {
        var result = FilterParser.Parse("name");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_TrailingInput_ShouldFail()
    {
        var result = FilterParser.Parse("a eq 1 b eq 2");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_UnbalancedCloseParen_ShouldFail()
    {
        var result = FilterParser.Parse("a eq 1)");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_UnterminatedQuote_ShouldPropagateLexError()
    {
        var result = FilterParser.Parse("name eq 'unterminated");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().StartWith("filter.lex.");
    }

    [Fact]
    public void Parse_CollectionOperator_ShouldFail()
    {
        var result = FilterParser.Parse("items any (x eq 1)");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    #endregion

    #region Edge Cases

    [Fact]
    public void Parse_MultipleOr_ShouldCreateNestedOrGroups()
    {
        var node = FilterParser.Parse("a eq 1 or b eq 2 or c eq 3").Value;

        var or = node.Should().BeOfType<FilterGroup>().Which;
        or.Operator.Should().Be(FilterGroupOperator.Or);
        or.Children.Should().HaveCount(3);
    }

    [Fact]
    public void Parse_MultipleAnd_ShouldCreateNestedAndGroups()
    {
        var node = FilterParser.Parse("a eq 1 and b eq 2 and c eq 3").Value;

        var and = node.Should().BeOfType<FilterGroup>().Which;
        and.Operator.Should().Be(FilterGroupOperator.And);
        and.Children.Should().HaveCount(3);
    }

    [Fact]
    public void Parse_NestedParentheses_ShouldParseCorrectly()
    {
        var node = FilterParser.Parse("((a eq 1))").Value;

        node.Should().BeOfType<FilterCondition>().Which.Field.Should().Be("a");
    }

    [Fact]
    public void Parse_NotNot_ShouldDoubleNegate()
    {
        var node = FilterParser.Parse("not not a eq 1").Value;

        var outer = node.Should().BeOfType<FilterNegation>().Which;
        var inner = outer.Child.Should().BeOfType<FilterNegation>().Which;
        inner.Child.Should().BeOfType<FilterCondition>().Which.Field.Should().Be("a");
    }

    [Fact]
    public void Parse_BetweenMissingLower_ShouldFail()
    {
        var result = FilterParser.Parse("age between and 5");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_BetweenMissingAnd_ShouldFail()
    {
        var result = FilterParser.Parse("age between 1 5");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_BetweenMissingUpper_ShouldFail()
    {
        var result = FilterParser.Parse("age between 1 and");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_BetweenNoLowerBound_ShouldFail()
    {
        var result = FilterParser.Parse("age between");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_BetweenMissingAndOperator_ShouldFail()
    {
        var result = FilterParser.Parse("age between 1 or 5");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_InMissingOpenParen_ShouldFail()
    {
        var result = FilterParser.Parse("status in a, b)");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_InMissingCloseParen_ShouldFail()
    {
        var result = FilterParser.Parse("status in (a, b");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_InEmptyList_ShouldFail()
    {
        var result = FilterParser.Parse("status in ()");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_InMissingValueAfterComma_ShouldFail()
    {
        var result = FilterParser.Parse("status in (a,)");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_InInvalidSeparator_ShouldFail()
    {
        var result = FilterParser.Parse("status in (a; b)");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().StartWith("filter.lex.");
    }

    [Fact]
    public void Parse_NotIn_ShouldWork()
    {
        var node = FilterParser.Parse("status notin (a, b)").Value;

        node.Should().BeOfType<FilterCondition>().Which.Operator.Should().Be(FilterOperator.NotIn);
    }

    [Fact]
    public void Parse_PipeInEmpty_ShouldFail()
    {
        var result = FilterParser.Parse("status|=");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_PipeInWhitespaceOnly_ShouldFail()
    {
        var result = FilterParser.Parse("status|=   ");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_NullEqualityWithOtherOp_ShouldFail()
    {
        var result = FilterParser.Parse("name gt null");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_SymbolConditionWithUnknownSymbol_ShouldFail()
    {
        var result = FilterParser.Parse("name~=value");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().StartWith("filter.lex.");
    }

    [Fact]
    public void Parse_WordConditionUnknownOperator_ShouldFail()
    {
        var result = FilterParser.Parse("name foo bar");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_QuotedValueWithSpecialChars_ShouldPreserve()
    {
        var node = FilterParser.Parse("name eq 'a,b,c'").Value;

        node.Should().BeOfType<FilterCondition>().Which.Value.Should().Be("a,b,c");
    }

    [Fact]
    public void Parse_DeeplyNestedGroups_ShouldParse()
    {
        var node = FilterParser.Parse("(a eq 1 and (b eq 2 or (c eq 3 and d eq 4)))").Value;

        var outer = node.Should().BeOfType<FilterGroup>().Which;
        outer.Operator.Should().Be(FilterGroupOperator.And);
    }

    [Fact]
    public void Parse_OrAndMix_ShouldRespectPrecedence()
    {
        var node = FilterParser.Parse("a eq 1 and b eq 2 or c eq 3").Value;

        var or = node.Should().BeOfType<FilterGroup>().Which;
        or.Operator.Should().Be(FilterGroupOperator.Or);
        or.Children[0].Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.And);
    }

    [Fact]
    public void Parse_NotWithParenthesizedOr_ShouldNegateGroup()
    {
        var node = FilterParser.Parse("not (a eq 1 or b eq 2)").Value;

        var neg = node.Should().BeOfType<FilterNegation>().Which;
        neg.Child.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.Or);
    }

    [Fact]
    public void Parse_NotWithParenthesizedAnd_ShouldNegateGroup()
    {
        var node = FilterParser.Parse("not (a eq 1 and b eq 2)").Value;

        var neg = node.Should().BeOfType<FilterNegation>().Which;
        neg.Child.Should().BeOfType<FilterGroup>().Which.Operator.Should().Be(FilterGroupOperator.And);
    }

    [Fact]
    public void Parse_NotWithSingleCondition_ShouldNegateCondition()
    {
        var node = FilterParser.Parse("not a eq 1").Value;

        var neg = node.Should().BeOfType<FilterNegation>().Which;
        neg.Child.Should().BeOfType<FilterCondition>().Which.Field.Should().Be("a");
    }

    [Fact]
    public void Parse_BetweenWithQuotedValues_ShouldParse()
    {
        var node = FilterParser.Parse("name between 'a' and 'z'").Value;

        var cond = node.Should().BeOfType<FilterCondition>().Which;
        cond.Operator.Should().Be(FilterOperator.Between);
        cond.Values.Should().Equal("a", "z");
    }

    [Fact]
    public void Parse_BetweenWithNumericValues_ShouldParse()
    {
        var node = FilterParser.Parse("age between 18 and 65").Value;

        var cond = node.Should().BeOfType<FilterCondition>().Which;
        cond.Values.Should().Equal("18", "65");
    }

    [Fact]
    public void Parse_InWithSingleValue_ShouldParse()
    {
        var node = FilterParser.Parse("status in (active)").Value;

        var cond = node.Should().BeOfType<FilterCondition>().Which;
        cond.Operator.Should().Be(FilterOperator.In);
        cond.Values.Should().Equal("active");
    }

    [Fact]
    public void Parse_InWithQuotedValues_ShouldParse()
    {
        var node = FilterParser.Parse("status in ('active', 'pending')").Value;

        var cond = node.Should().BeOfType<FilterCondition>().Which;
        cond.Values.Should().Equal("active", "pending");
    }

    [Fact]
    public void Parse_PipeInWithSingleValue_ShouldParse()
    {
        var node = FilterParser.Parse("status|=active").Value;

        var cond = node.Should().BeOfType<FilterCondition>().Which;
        cond.Operator.Should().Be(FilterOperator.In);
        cond.Values.Should().Equal("active");
    }

    [Fact]
    public void Parse_SymbolConditionWithAllSymbols_ShouldMapCorrectly()
    {
        var tests = new (string text, FilterOperator op)[]
        {
            ("a==1", FilterOperator.Eq),
            ("a!=1", FilterOperator.Ne),
            ("a<>1", FilterOperator.Ne),
            ("a>1", FilterOperator.Gt),
            ("a>=1", FilterOperator.Gte),
            ("a<1", FilterOperator.Lt),
            ("a<=1", FilterOperator.Lte),
            ("a@=1", FilterOperator.Contains),
            ("a^=1", FilterOperator.StartsWith),
            ("a$=1", FilterOperator.EndsWith),
        };

        foreach (var (text, op) in tests)
        {
            var node = FilterParser.Parse(text).Value;
            node.Should().BeOfType<FilterCondition>().Which.Operator.Should().Be(op);
        }
    }

    [Fact]
    public void Parse_CaseInsensitiveOperators_ShouldSetFlag()
    {
        var tests = new (string text, FilterOperator op)[]
        {
            ("a ieq 1", FilterOperator.Eq),
            ("a ineq 1", FilterOperator.Ne),
            ("a igt 1", FilterOperator.Gt),
            ("a igte 1", FilterOperator.Gte),
            ("a ilt 1", FilterOperator.Lt),
            ("a ilte 1", FilterOperator.Lte),
            ("a icontains 1", FilterOperator.Contains),
            ("a istartswith 1", FilterOperator.StartsWith),
            ("a iendswith 1", FilterOperator.EndsWith),
        };

        foreach (var (text, op) in tests)
        {
            var node = FilterParser.Parse(text).Value;
            var cond = node.Should().BeOfType<FilterCondition>().Which;
            cond.Operator.Should().Be(op);
            cond.CaseInsensitive.Should().BeTrue();
        }
    }

    [Fact]
    public void Parse_MixedCaseOperators_ShouldWork()
    {
        var node = FilterParser.Parse("Name IEq 'Ada'").Value;

        var cond = node.Should().BeOfType<FilterCondition>().Which;
        cond.Field.Should().Be("Name");
        cond.Operator.Should().Be(FilterOperator.Eq);
        cond.CaseInsensitive.Should().BeTrue();
    }

    [Fact]
    public void Parse_OrWithFailedAnd_ShouldPropagateError()
    {
        var result = FilterParser.Parse("a eq 1 or b");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_ParenthesizedFailedExpression_ShouldPropagateError()
    {
        var result = FilterParser.Parse("(a eq 1 or b)");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    [Fact]
    public void Parse_UnknownSymbol_ShouldFail()
    {
        var result = FilterParser.Parse("name~=value");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().StartWith("filter.lex.");
    }

    [Fact]
    public void Parse_UnknownWordOperator_ShouldFail()
    {
        var result = FilterParser.Parse("name foo bar");

        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    #endregion

    #region Internal Method Tests (for 100% coverage)

    [Fact]
    public void ParseSymbolCondition_UnknownSymbol_ShouldDefaultToEq()
    {
        // Arrange: create tokens as they would be after ParseCondition has advanced past the symbol
        var tokens = new List<FilterToken>
        {
            new(FilterTokenKind.Field, "name", 0),
            new(FilterTokenKind.Symbol, "~=", 5),
            new(FilterTokenKind.Value, "value", 7),
            new(FilterTokenKind.End, string.Empty, 12)
        };

        // Act: call internal method directly - index should point to the value token (2)
        int index = 2;
        var result = FilterParser.ParseSymbolCondition(tokens[0], tokens[1], tokens, ref index);

        // Assert: should default to Eq (the switch default case at line 216)
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeOfType<FilterCondition>()
            .Which.Operator.Should().Be(FilterOperator.Eq);
    }

    [Fact]
    public void ParseWordCondition_UnknownOperator_ShouldFail()
    {
        // Arrange: create tokens with unknown word operator
        var tokens = new List<FilterToken>
        {
            new(FilterTokenKind.Field, "name", 0),
            new(FilterTokenKind.Word, "unknownop", 5),
            new(FilterTokenKind.Value, "value", 15),
            new(FilterTokenKind.End, string.Empty, 20)
        };

        // Act: call internal method directly - index should point to the value token (2)
        int index = 2;
        var result = FilterParser.ParseWordCondition(tokens[0], tokens[1], tokens, ref index);

        // Assert: should fail with invalid filter (the switch default case at line 253)
        result.IsFailure.Should().BeTrue();
        result.Errors[0].Code.Should().Be("query.invalid_filter");
    }

    #endregion
}
