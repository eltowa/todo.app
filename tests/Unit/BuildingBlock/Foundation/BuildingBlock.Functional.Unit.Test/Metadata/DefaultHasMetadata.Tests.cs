namespace BuildingBlock.Functional.Unit.Test.Metadata;

using BuildingBlock.Functional.Metadata;

public sealed class DefaultHasMetadataTests
{
    [Fact]
    public void Constructor_InitializesWithEmptyMetadata()
    {
        var entity = new DefaultHasMetadata();

        entity.Metadata.Should().NotBeNull();
        entity.Metadata.HasMetadata().Should().BeFalse();
        entity.Metadata.Count.Should().Be(0);
    }

    [Fact]
    public void MetadataProperty_CanBeReplaced()
    {
        var entity = new DefaultHasMetadata();
        var metadata = DefaultMetadata.From(
            new KeyValuePair<string, object>("key", "value"));

        entity.Metadata = metadata;

        entity.Metadata.Should().BeSameAs(metadata);
    }

    [Fact]
    public void Instances_HaveIndependentMetadata()
    {
        var first = new DefaultHasMetadata();
        var second = new DefaultHasMetadata();

        first.Metadata.WithMetadata("key", "value");

        first.Metadata.Count.Should().Be(1);
        second.Metadata.Count.Should().Be(0);
    }

    [Fact]
    public void ImplementsIHasMetadata()
    {
        var entity = new DefaultHasMetadata();

        IHasMetadata hasMetadata = entity;

        hasMetadata.Should().BeSameAs(entity);
        hasMetadata.Metadata.Should().BeSameAs(entity.Metadata);
    }

    [Fact]
    public void Extensions_OperateOnTheEntityMetadata()
    {
        var entity = new DefaultHasMetadata();

        entity.HasMetadata().Should().BeFalse();
        entity.WithMetadata("key", 42).Should().BeSameAs(entity.Metadata);
        entity.HasMetadata().Should().BeTrue();
        entity.HasMetadata("key").Should().BeTrue();
        entity.HasMetadata("key", out var found).Should().BeTrue();
        found.Should().Be(42);
        entity.GetMetadata("key").Should().Be(42);
        entity.GetMetadata<int>("key").Should().Be(42);
        entity.TryGetMetadata("key", out int typed).Should().BeTrue();
        typed.Should().Be(42);

        entity.WithoutMetadata("key", out var removed).Should().BeTrue();
        removed.Should().Be(42);
        entity.HasMetadata("key").Should().BeFalse();
    }
}
