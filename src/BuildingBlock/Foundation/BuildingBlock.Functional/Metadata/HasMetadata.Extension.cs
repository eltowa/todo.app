
namespace BuildingBlock.Functional.Metadata;

public static class MetadataCollectionExtensions
{
    #region Factory

    public static TMetadataCollection EmptyMetadata<TMetadataCollection>()
        where TMetadataCollection :
            IMetadataCollection,
            IMetadataCollectionFactory<TMetadataCollection>
        => TMetadataCollection.Empty();

    public static TMetadataCollection CreateMetadata<TMetadataCollection>(
        IDictionary<string, object> dictionary)
        where TMetadataCollection :
            IMetadataCollection,
            IMetadataCollectionFactory<TMetadataCollection>
    {
        MetadataGuard.Parameter.Required(dictionary, nameof(dictionary));

        return TMetadataCollection.From(dictionary);
    }

    public static TMetadataCollection CreateMetadata<TMetadataCollection>(
        params KeyValuePair<string, object>[] parameters)
        where TMetadataCollection :
            IMetadataCollection,
            IMetadataCollectionFactory<TMetadataCollection>
    {
        MetadataGuard.Parameter.Required(parameters, nameof(parameters));

        return TMetadataCollection.From(parameters);
    }

    #endregion

    #region Presence

    public static bool HasMetadata(
        this IHasMetadata source)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.HasMetadata();
    }

    public static bool HasMetadata(
        this IHasMetadata source,
        string key)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.HasMetadata(key);
    }

    public static bool HasMetadata(
        this IHasMetadata source,
        string key,
        out object? value)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.HasMetadata(key, out value);
    }

    #endregion

    #region Retrieval

    public static object? GetMetadata(
        this IHasMetadata source,
        string key)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.GetMetadata(key);
    }

    public static T? GetMetadata<T>(
        this IHasMetadata source,
        string key)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.GetMetadata<T>(key);
    }

    public static bool TryGetMetadata(
        this IHasMetadata source,
        string key,
        out object? value)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.TryGetMetadata(key, out value);
    }

    public static bool TryGetMetadata<T>(
        this IHasMetadata source,
        string key,
        out T? value)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.TryGetMetadata(key, out value);
    }

    #endregion

    #region Composition

    public static IMetadataCollection WithMetadata(
        this IHasMetadata source,
        string key,
        object value,
        bool isRequired = MetadataConstant.Value.Required.Default)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.WithMetadata(key, value, isRequired);
    }

    public static IMetadataCollection WithMetadata(
        this IHasMetadata source,
        params KeyValuePair<string, object>[] parameters)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));
        MetadataGuard.Parameter.Required(parameters, nameof(parameters));

        return source.Metadata.WithMetadata(parameters);
    }

    public static IMetadataCollection WithMetadata(
        this IHasMetadata source,
        IMetadataCollection metadata)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));
        MetadataGuard.Parameter.Required(metadata, nameof(metadata));

        return source.Metadata.WithMetadata(metadata);
    }

    public static IMetadataCollection WithMetadata<TMetadataCollection>(
        this IHasMetadata<TMetadataCollection> source,
        TMetadataCollection metadata)
        where TMetadataCollection : IMetadataCollection
    {
        MetadataGuard.Parameter.Required(source, nameof(source));
        MetadataGuard.Parameter.Required(metadata, nameof(metadata));

        return source.Metadata.WithMetadata(metadata);
    }

    #endregion

    #region Removal

    public static IMetadataCollection WithoutMetadata(
        this IHasMetadata source)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.WithoutMetadata();
    }

    public static IMetadataCollection WithoutMetadata(
        this IHasMetadata source,
        string key)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.WithoutMetadata(key);
    }

    #endregion

    #region Absence

    public static bool WithoutMetadata(
        this IHasMetadata source,
        string key,
        out object? value)
    {
        MetadataGuard.Parameter.Required(source, nameof(source));

        return source.Metadata.WithoutMetadata(key, out value);
    }

    #endregion
}
