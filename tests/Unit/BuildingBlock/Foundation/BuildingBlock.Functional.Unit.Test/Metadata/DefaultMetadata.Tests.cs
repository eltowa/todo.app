namespace BuildingBlock.Functional.Unit.Test.Metadata;

using BuildingBlock.Functional.Metadata;

public sealed class DefaultMetadataTests
{
    #region Factory

    [Fact]
    public void Empty_ReturnsEmptyCollection()
    {
        var metadata = DefaultMetadata.Empty();

        metadata.Should().NotBeNull();
        metadata.HasMetadata().Should().BeFalse();
        metadata.Count.Should().Be(0);
    }

    [Fact]
    public void From_Params_ReturnsCollectionWithEntries()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key1", "value1"),
            new KeyValuePair<string, object>("key2", 42));

        metadata.Count.Should().Be(2);
        metadata.GetMetadata("key1").Should().Be("value1");
        metadata.GetMetadata("key2").Should().Be(42);
    }

    [Fact]
    public void From_Dictionary_CopiesEntries()
    {
        var dictionary = new Dictionary<string, object>
        {
            ["key1"] = "value1",
            ["key2"] = 42,
        };

        var metadata = DefaultMetadata.From(dictionary);

        metadata.Count.Should().Be(2);
        dictionary["key1"] = "changed";
        metadata.GetMetadata("key1").Should().Be("value1");
    }

    [Fact]
    public void From_EmptyParameters_ReturnsEmptyCollection()
    {
        DefaultMetadata.From(Array.Empty<KeyValuePair<string, object>>())
            .HasMetadata().Should().BeFalse();
    }

    [Fact]
    public void From_NullParameters_ThrowsForParametersArgument()
    {
        Action act = () => DefaultMetadata.From((KeyValuePair<string, object>[])null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.parameters.required*")
            .Which.ParamName.Should().Be("parameters");
    }

    [Fact]
    public void From_NullDictionary_ThrowsForDictionaryArgument()
    {
        Action act = () => DefaultMetadata.From((IDictionary<string, object>)null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.dictionary.required*")
            .Which.ParamName.Should().Be("dictionary");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void From_WithInvalidKey_Throws(string? key)
    {
        Action act = () => DefaultMetadata.From(
            new KeyValuePair<string, object>(key!, "value"));

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.required*");
    }

    [Fact]
    public void From_WithTooLongKey_Throws()
    {
        var key = new string('k', MetadataConstant.Key.Length.Max + 1);

        Action act = () => DefaultMetadata.From(
            new Dictionary<string, object> { [key] = "value" });

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.length*");
    }

    [Fact]
    public void From_WithNullValue_StoresNull()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", null!));

        metadata.HasMetadata("key").Should().BeTrue();
        metadata.GetMetadata("key").Should().BeNull();
    }

    [Fact]
    public void From_WithDuplicateKeys_LastValueWins()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "first"),
            new KeyValuePair<string, object>("key", "last"));

        metadata.Count.Should().Be(1);
        metadata.GetMetadata("key").Should().Be("last");
    }

    #endregion

    #region Presence

    [Fact]
    public void HasMetadata_ReflectsWhetherEntriesExist()
    {
        var metadata = DefaultMetadata.Empty();

        metadata.HasMetadata().Should().BeFalse();
        metadata.WithMetadata("key", "value");
        metadata.HasMetadata().Should().BeTrue();
    }

    [Theory]
    [InlineData("key", true)]
    [InlineData("missing", false)]
    public void HasMetadata_WithKey_ReturnsWhetherKeyExists(string key, bool expected)
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "value"));

        metadata.HasMetadata(key).Should().Be(expected);
    }

    [Fact]
    public void HasMetadata_WithOutParameter_ReturnsValueWhenKeyExists()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "value"));

        metadata.HasMetadata("key", out var value).Should().BeTrue();
        value.Should().Be("value");
    }

    [Fact]
    public void HasMetadata_WithOutParameter_ReturnsNullWhenKeyIsMissing()
    {
        var metadata = DefaultMetadata.Empty();

        metadata.HasMetadata("missing", out var value).Should().BeFalse();
        value.Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void HasMetadata_WithInvalidKey_Throws(string? key)
    {
        Action act = () => DefaultMetadata.Empty().HasMetadata(key!);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.required*");
    }

    [Fact]
    public void HasMetadata_WithTooLongKey_Throws()
    {
        var key = new string('k', MetadataConstant.Key.Length.Max + 1);

        Action act = () => DefaultMetadata.Empty().HasMetadata(key);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.length*");
    }

    #endregion

    #region Retrieval

    [Fact]
    public void GetMetadata_WithExistingKey_ReturnsValue()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "value"));

        metadata.GetMetadata("key").Should().Be("value");
    }

    [Fact]
    public void GetMetadata_WithMissingKey_ReturnsNull()
    {
        DefaultMetadata.Empty().GetMetadata("missing").Should().BeNull();
    }

    [Fact]
    public void GetMetadata_Generic_WithMatchingType_ReturnsTypedValue()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", 42));

        metadata.GetMetadata<int>("key").Should().Be(42);
    }

    [Fact]
    public void GetMetadata_Generic_WithWrongType_ReturnsDefault()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "not an int"));

        metadata.GetMetadata<int>("key").Should().Be(default);
    }

    [Fact]
    public void TryGetMetadata_WithExistingKey_ReturnsTrueAndValue()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "value"));

        metadata.TryGetMetadata("key", out var value).Should().BeTrue();
        value.Should().Be("value");
    }

    [Fact]
    public void TryGetMetadata_WithMissingKey_ReturnsFalseAndNull()
    {
        var metadata = DefaultMetadata.Empty();

        metadata.TryGetMetadata("missing", out var value).Should().BeFalse();
        value.Should().BeNull();
    }

    [Fact]
    public void TryGetMetadata_Generic_WithMatchingType_ReturnsTrueAndValue()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", 42));

        metadata.TryGetMetadata("key", out int value).Should().BeTrue();
        value.Should().Be(42);
    }

    [Fact]
    public void TryGetMetadata_Generic_WithWrongType_ReturnsFalseAndDefault()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "not an int"));

        metadata.TryGetMetadata("key", out int value).Should().BeFalse();
        value.Should().Be(default);
    }

    [Fact]
    public void GetMetadata_WithInvalidKey_Throws()
    {
        Action act = () => DefaultMetadata.Empty().GetMetadata("  ");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.required*");
    }

    [Fact]
    public void TryGetMetadata_WithTooLongKey_Throws()
    {
        var key = new string('k', MetadataConstant.Key.Length.Max + 1);

        Action act = () => DefaultMetadata.Empty().TryGetMetadata(key, out object? _);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.length*");
    }

    #endregion

    #region Composition

    [Fact]
    public void WithMetadata_SinglePair_AddsEntryAndReturnsSameCollection()
    {
        var metadata = DefaultMetadata.Empty();

        var result = metadata.WithMetadata("key", "value");

        result.Should().BeSameAs(metadata);
        metadata.GetMetadata("key").Should().Be("value");
    }

    [Fact]
    public void WithMetadata_SinglePair_UpdatesExistingEntry()
    {
        var metadata = DefaultMetadata.Empty();
        metadata.WithMetadata("key", "old");

        metadata.WithMetadata("key", "new");

        metadata.Count.Should().Be(1);
        metadata.GetMetadata("key").Should().Be("new");
    }

    [Fact]
    public void WithMetadata_WithRequiredNullValue_Throws()
    {
        var metadata = DefaultMetadata.Empty();

        Action act = () => metadata.WithMetadata("key", null!, isRequired: true);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.value.required*");
    }

    [Fact]
    public void WithMetadata_WithNullValueAllowed_StoresNull()
    {
        var metadata = DefaultMetadata.Empty();

        metadata.WithMetadata("key", null!);

        metadata.HasMetadata("key").Should().BeTrue();
        metadata.GetMetadata("key").Should().BeNull();
    }

    [Fact]
    public void WithMetadata_Params_AddsAllEntries()
    {
        var metadata = DefaultMetadata.Empty();

        var result = metadata.WithMetadata(
            new KeyValuePair<string, object>("key1", "value1"),
            new KeyValuePair<string, object>("key2", "value2"));

        result.Should().BeSameAs(metadata);
        metadata.Count.Should().Be(2);
    }

    [Fact]
    public void WithMetadata_NullParameters_Throws()
    {
        Action act = () => DefaultMetadata.Empty()
            .WithMetadata((KeyValuePair<string, object>[])null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.parameters.required*");
    }

    [Fact]
    public void WithMetadata_EmptyParameters_IsNoOp()
    {
        var metadata = DefaultMetadata.Empty();

        metadata.WithMetadata(Array.Empty<KeyValuePair<string, object>>())
            .Should().BeSameAs(metadata);
        metadata.HasMetadata().Should().BeFalse();
    }

    [Fact]
    public void WithMetadata_Collection_MergesEntries()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key1", "value1"));
        var other = DefaultMetadata.From(
            new KeyValuePair<string, object>("key2", "value2"));

        metadata.WithMetadata(other);

        metadata.Count.Should().Be(2);
        metadata.GetMetadata("key1").Should().Be("value1");
        metadata.GetMetadata("key2").Should().Be("value2");
    }

    [Fact]
    public void WithMetadata_NullCollection_Throws()
    {
        Action act = () => DefaultMetadata.Empty()
            .WithMetadata((IMetadataCollection)null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.metadata.required*")
            .Which.ParamName.Should().Be("metadata");
    }

    [Fact]
    public void WithMetadata_SelfCollection_IsNoOp()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "value"));

        metadata.WithMetadata(metadata).Should().BeSameAs(metadata);
        metadata.Count.Should().Be(1);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void WithMetadata_WithInvalidKey_Throws(string? key)
    {
        Action act = () => DefaultMetadata.Empty().WithMetadata(key!, "value");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.required*");
    }

    [Fact]
    public void WithMetadata_WithTooLongKey_Throws()
    {
        var key = new string('k', MetadataConstant.Key.Length.Max + 1);

        Action act = () => DefaultMetadata.Empty().WithMetadata(key, "value");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.length*");
    }

    #endregion

    #region Removal

    [Fact]
    public void WithoutMetadata_ClearsAllEntries()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key1", "value1"),
            new KeyValuePair<string, object>("key2", "value2"));

        metadata.WithoutMetadata().Should().BeSameAs(metadata);

        metadata.HasMetadata().Should().BeFalse();
        metadata.Count.Should().Be(0);
    }

    [Fact]
    public void WithoutMetadata_WithKey_RemovesOnlyThatKey()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key1", "value1"),
            new KeyValuePair<string, object>("key2", "value2"));

        metadata.WithoutMetadata("key1").Should().BeSameAs(metadata);

        metadata.HasMetadata("key1").Should().BeFalse();
        metadata.HasMetadata("key2").Should().BeTrue();
    }

    [Fact]
    public void WithoutMetadata_WithMissingKey_IsNoOp()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "value"));

        metadata.WithoutMetadata("missing").Should().BeSameAs(metadata);
        metadata.Count.Should().Be(1);
    }

    [Fact]
    public void WithoutMetadata_WithOutParameter_RemovesAndReturnsValue()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "value"));

        metadata.WithoutMetadata("key", out var value).Should().BeTrue();

        value.Should().Be("value");
        metadata.HasMetadata("key").Should().BeFalse();
    }

    [Fact]
    public void WithoutMetadata_WithOutParameter_ForMissingKey_ReturnsFalse()
    {
        var metadata = DefaultMetadata.Empty();

        metadata.WithoutMetadata("missing", out var value).Should().BeFalse();

        value.Should().BeNull();
    }

    [Fact]
    public void WithoutMetadata_WithInvalidKey_Throws()
    {
        Action act = () => DefaultMetadata.Empty().WithoutMetadata("   ");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.required*");
    }

    [Fact]
    public void WithoutMetadata_WithTooLongKey_Throws()
    {
        var key = new string('k', MetadataConstant.Key.Length.Max + 1);

        Action act = () => DefaultMetadata.Empty().WithoutMetadata(key, out object? _);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.length*");
    }

    #endregion

    #region IDictionary surface

    [Fact]
    public void DictionaryMembers_ReadAndWriteEntries()
    {
        var metadata = DefaultMetadata.Empty();

        metadata["key"] = "value";
        metadata.ContainsKey("key").Should().BeTrue();
        metadata.Keys.Should().ContainSingle().Which.Should().Be("key");
        metadata.Values.Should().ContainSingle().Which.Should().Be("value");
        metadata.TryGetValue("key", out var value).Should().BeTrue();
        value.Should().Be("value");

        metadata.Remove("key").Should().BeTrue();
        metadata.Count.Should().Be(0);
    }

    [Fact]
    public void DictionaryMembers_AddAndClearEntries()
    {
        var metadata = DefaultMetadata.Empty();

        metadata.Add("key", "value");
        metadata.Should().ContainSingle();

        metadata.Clear();
        metadata.Should().BeEmpty();
    }

    [Fact]
    public void DictionaryMembers_EnumerateEntries()
    {
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "value"));

        metadata.Should().ContainSingle()
            .Which.Should().Be(new KeyValuePair<string, object>("key", "value"));
    }

    #endregion
}
