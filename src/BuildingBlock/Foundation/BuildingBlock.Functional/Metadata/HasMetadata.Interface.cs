namespace BuildingBlock.Functional.Metadata;

public interface IHasMetadata
{
    IMetadataCollection Metadata { get; }
}

public interface IHasMetadata<TMetadataCollection>
    : IHasMetadata
    where TMetadataCollection : IMetadataCollection
{
    new TMetadataCollection Metadata { get; }
}