namespace BuildingBlock.Functional.Metadata;

public interface IMetadataCollection : IDictionary<string, object>
{

    // Presence
    bool HasMetadata();
    bool HasMetadata(string key);
    bool HasMetadata(string key, out object? value);

    // Retrieval
    object? GetMetadata(string key);
    T? GetMetadata<T>(string key);
    bool TryGetMetadata(string key, out object? value);
    bool TryGetMetadata<T>(string key, out T? value);

    // Composition
    IMetadataCollection WithMetadata(
        string key,
        object value,
        bool isRequired = MetadataConstant.Value.Required.Default);

    IMetadataCollection WithMetadata(
        params KeyValuePair<string, object>[] parameters);

    IMetadataCollection WithMetadata(IMetadataCollection metadata);

    // Removal
    IMetadataCollection WithoutMetadata();
    IMetadataCollection WithoutMetadata(string key);
    bool WithoutMetadata(string key, out object? value);
}

public interface IMetadataCollectionFactory<TMetadataCollection>
    where TMetadataCollection : IMetadataCollection
{
    static abstract TMetadataCollection Empty();

    static abstract TMetadataCollection From(
        IDictionary<string, object> dictionary);

    static abstract TMetadataCollection From(
        params KeyValuePair<string, object>[] parameters);
}