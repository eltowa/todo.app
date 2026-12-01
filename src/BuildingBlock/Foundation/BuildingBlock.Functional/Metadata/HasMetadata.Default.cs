namespace BuildingBlock.Functional.Metadata;

public class DefaultHasMetadata : IHasMetadata
{
    public IMetadataCollection Metadata { get; set; } = DefaultMetadata.Empty();
}
