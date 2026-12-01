namespace BuildingBlock.Functional.Unit.Test.Metadata;

using BuildingBlock.Functional.Metadata;

public sealed class HasMetadataExtensionsTests
{
    private sealed class TestEntity : IHasMetadata
    {
        public IMetadataCollection Metadata { get; set; } = DefaultMetadata.Empty();
    }

    private sealed class TypedEntity : IHasMetadata<DefaultMetadata>
    {
        public DefaultMetadata Metadata { get; set; } = DefaultMetadata.Empty();

        IMetadataCollection IHasMetadata.Metadata => Metadata;
    }

    #region Factory helpers

    [Fact]
    public void EmptyMetadata_CreatesEmptyCollection()
    {
        var metadata = MetadataCollectionExtensions.EmptyMetadata<DefaultMetadata>();

        metadata.Should().NotBeNull();
        metadata.HasMetadata().Should().BeFalse();
    }

    [Fact]
    public void CreateMetadata_FromDictionary_CopiesEntries()
    {
        var dictionary = new Dictionary<string, object> { ["key"] = "value" };

        var metadata = MetadataCollectionExtensions.CreateMetadata<DefaultMetadata>(dictionary);

        metadata.GetMetadata("key").Should().Be("value");
    }

    [Fact]
    public void CreateMetadata_FromParams_CopiesEntries()
    {
        var metadata = MetadataCollectionExtensions.CreateMetadata<DefaultMetadata>(
            new KeyValuePair<string, object>("key", "value"));

        metadata.GetMetadata("key").Should().Be("value");
    }

    [Fact]
    public void CreateMetadata_WithNullDictionary_Throws()
    {
        Action act = () => MetadataCollectionExtensions
            .CreateMetadata<DefaultMetadata>((IDictionary<string, object>)null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.dictionary.required*");
    }

    [Fact]
    public void CreateMetadata_WithNullParameters_Throws()
    {
        Action act = () => MetadataCollectionExtensions
            .CreateMetadata<DefaultMetadata>((KeyValuePair<string, object>[])null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.parameters.required*");
    }

    #endregion

    #region Presence

    [Fact]
    public void HasMetadata_ReflectsEntityMetadata()
    {
        var entity = new TestEntity();

        entity.HasMetadata().Should().BeFalse();
        entity.Metadata.WithMetadata("key", "value");
        entity.HasMetadata().Should().BeTrue();
    }

    [Theory]
    [InlineData("key", true)]
    [InlineData("missing", false)]
    public void HasMetadata_WithKey_ReflectsEntityMetadata(string key, bool expected)
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key", "value")),
        };

        entity.HasMetadata(key).Should().Be(expected);
    }

    [Fact]
    public void HasMetadata_WithOutParameter_ReturnsStoredValue()
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key", "value")),
        };

        entity.HasMetadata("key", out var value).Should().BeTrue();
        value.Should().Be("value");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void HasMetadata_WithInvalidKey_Throws(string? key)
    {
        var entity = new TestEntity();

        Action act = () => entity.HasMetadata(key!);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.required*");
    }

    [Fact]
    public void HasMetadata_WithNullSource_Throws()
    {
        Action act = () => MetadataCollectionExtensions.HasMetadata((IHasMetadata)null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.source.required*")
            .Which.ParamName.Should().Be("source");
    }

    #endregion

    #region Retrieval

    [Fact]
    public void GetMetadata_WithKey_ReturnsValue()
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key", "value")),
        };

        entity.GetMetadata("key").Should().Be("value");
        entity.GetMetadata("missing").Should().BeNull();
    }

    [Fact]
    public void GetMetadata_Generic_ReturnsTypedValueOrDefault()
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key", 42)),
        };

        entity.GetMetadata<int>("key").Should().Be(42);
        entity.GetMetadata<string>("key").Should().BeNull();
    }

    [Fact]
    public void TryGetMetadata_WithKey_ReturnsValueOrNull()
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key", "value")),
        };

        entity.TryGetMetadata("key", out var value).Should().BeTrue();
        value.Should().Be("value");
        entity.TryGetMetadata("missing", out value).Should().BeFalse();
        value.Should().BeNull();
    }

    [Fact]
    public void TryGetMetadata_Generic_ReturnsTypedValueOrDefault()
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key", 42)),
        };

        entity.TryGetMetadata("key", out int value).Should().BeTrue();
        value.Should().Be(42);
        entity.TryGetMetadata("key", out string? text).Should().BeFalse();
        text.Should().BeNull();
    }

    [Fact]
    public void GetMetadata_WithTooLongKey_Throws()
    {
        var entity = new TestEntity();
        var key = new string('k', MetadataConstant.Key.Length.Max + 1);

        Action act = () => entity.GetMetadata(key);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.length*");
    }

    [Fact]
    public void GetMetadata_WithNullSource_Throws()
    {
        Action act = () => MetadataCollectionExtensions.GetMetadata((IHasMetadata)null!, "key");

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.source.required*");
    }

    [Fact]
    public void TryGetMetadata_Generic_WithNullSource_Throws()
    {
        Action act = () => MetadataCollectionExtensions.TryGetMetadata<int>((IHasMetadata)null!, "key", out _);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.source.required*");
    }

    #endregion

    #region Composition

    [Fact]
    public void WithMetadata_SinglePair_AddsEntryToEntityMetadata()
    {
        var entity = new TestEntity();

        var result = entity.WithMetadata("key", "value");

        result.Should().BeSameAs(entity.Metadata);
        entity.Metadata.GetMetadata("key").Should().Be("value");
    }

    [Fact]
    public void WithMetadata_WithRequiredNullValue_Throws()
    {
        var entity = new TestEntity();

        Action act = () => entity.WithMetadata("key", null!, isRequired: true);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.value.required*");
    }

    [Fact]
    public void WithMetadata_Params_AddsAllEntries()
    {
        var entity = new TestEntity();

        entity.WithMetadata(
            new KeyValuePair<string, object>("key1", "value1"),
            new KeyValuePair<string, object>("key2", "value2"));

        entity.Metadata.Count.Should().Be(2);
    }

    [Fact]
    public void WithMetadata_NullParameters_Throws()
    {
        var entity = new TestEntity();

        Action act = () => entity.WithMetadata((KeyValuePair<string, object>[])null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.parameters.required*");
    }

    [Fact]
    public void WithMetadata_Collection_MergesEntries()
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key1", "value1")),
        };
        var other = DefaultMetadata.From(new KeyValuePair<string, object>("key2", "value2"));

        entity.WithMetadata(other).Should().BeSameAs(entity.Metadata);

        entity.Metadata.Count.Should().Be(2);
    }

    [Fact]
    public void WithMetadata_TypedEntity_MergesEntries()
    {
        var entity = new TypedEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key1", "value1")),
        };
        var other = DefaultMetadata.From(new KeyValuePair<string, object>("key2", "value2"));

        entity.WithMetadata(other).Should().BeSameAs(entity.Metadata);

        entity.Metadata.Count.Should().Be(2);
    }

    [Fact]
    public void WithMetadata_NullCollection_Throws()
    {
        var entity = new TestEntity();

        Action act = () => entity.WithMetadata((IMetadataCollection)null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.metadata.required*");
    }

    [Fact]
    public void WithMetadata_WithNullSource_Throws()
    {
        Action act = () => MetadataCollectionExtensions
            .WithMetadata((IHasMetadata)null!, "key", "value");

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.source.required*");
    }

    #endregion

    #region Removal and absence

    [Fact]
    public void WithoutMetadata_ClearsEntityMetadata()
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key", "value")),
        };

        entity.WithoutMetadata().Should().BeSameAs(entity.Metadata);

        entity.Metadata.HasMetadata().Should().BeFalse();
    }

    [Fact]
    public void WithoutMetadata_WithKey_RemovesEntry()
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key", "value")),
        };

        entity.WithoutMetadata("key").Should().BeSameAs(entity.Metadata);

        entity.Metadata.HasMetadata("key").Should().BeFalse();
    }

    [Fact]
    public void WithoutMetadata_WithOutParameter_RemovesAndReturnsValue()
    {
        var entity = new TestEntity
        {
            Metadata = DefaultMetadata.From(new KeyValuePair<string, object>("key", "value")),
        };

        entity.WithoutMetadata("key", out var value).Should().BeTrue();

        value.Should().Be("value");
        entity.Metadata.HasMetadata("key").Should().BeFalse();
    }

    [Fact]
    public void WithoutMetadata_WithOutParameter_ForMissingKey_ReturnsFalse()
    {
        var entity = new TestEntity();

        entity.WithoutMetadata("missing", out var value).Should().BeFalse();

        value.Should().BeNull();
    }

    [Fact]
    public void WithoutMetadata_WithInvalidKey_Throws()
    {
        var entity = new TestEntity();

        Action act = () => entity.WithoutMetadata("  ");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.required*");
    }

    [Fact]
    public void WithoutMetadata_WithNullSource_Throws()
    {
        Action act = () => MetadataCollectionExtensions.WithoutMetadata((IHasMetadata)null!);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.source.required*");
    }

    [Fact]
    public void WithoutMetadata_WithOutParameterAndNullSource_Throws()
    {
        Action act = () => MetadataCollectionExtensions.WithoutMetadata((IHasMetadata)null!, "key", out _);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.source.required*");
    }

    #endregion
}
