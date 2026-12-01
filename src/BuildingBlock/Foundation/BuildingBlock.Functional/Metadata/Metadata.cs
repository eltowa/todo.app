namespace BuildingBlock.Functional.Metadata;

public class DefaultMetadata :
    Dictionary<string, object>,
    IMetadataCollection,
    IMetadataCollectionFactory<DefaultMetadata>
{
    #region Constructors

    private DefaultMetadata()
    {
    }

    private DefaultMetadata(
        IEnumerable<KeyValuePair<string, object>> parameters)
    {
        foreach (var parameter in ValidateParameters(parameters))
            this[parameter.Key] = parameter.Value;
    }

    private static IEnumerable<KeyValuePair<string, object>> ValidateParameters(
        IEnumerable<KeyValuePair<string, object>> parameters)
    {
        MetadataGuard.Parameter.Required(parameters, nameof(parameters));

        foreach (var parameter in parameters)
        {
            GuardKey(parameter.Key);
            MetadataGuard.Value.Required(parameter.Value);
        }

        return parameters;
    }

    private static void GuardKey(string key)
    {
        MetadataGuard.Key.Required(key);
        MetadataGuard.Key.Length(key);
    }

    #endregion

    #region Factory

    public static DefaultMetadata Empty()
        => new();

    public static DefaultMetadata From(
        params KeyValuePair<string, object>[] parameters)
        => new(parameters);

    public static DefaultMetadata From(
        IDictionary<string, object> dictionary)
    {
        MetadataGuard.Parameter.Required(dictionary, nameof(dictionary));
        return new(dictionary);
    }

    #endregion

    #region Presence

    public bool HasMetadata()
        => Count > 0;

    public bool HasMetadata(string key)
    {
        GuardKey(key);
        return ContainsKey(key);
    }

    public bool HasMetadata(string key, out object? value)
        => TryGetMetadata(key, out value);

    #endregion

    #region Retrieval

    public object? GetMetadata(string key)
    {
        GuardKey(key);

        return TryGetValue(key, out var value)
            ? value
            : null;
    }

    public T? GetMetadata<T>(string key)
    {
        GuardKey(key);

        return TryGetValue(key, out var value) && value is T result
            ? result
            : default;
    }

    public bool TryGetMetadata(string key, out object? value)
    {
        GuardKey(key);
        return TryGetValue(key, out value);
    }

    public bool TryGetMetadata<T>(string key, out T? value)
    {
        GuardKey(key);

        if (TryGetValue(key, out var result) && result is T typedValue)
        {
            value = typedValue;
            return true;
        }

        value = default;
        return false;
    }

    #endregion

    #region Composition

    public IMetadataCollection WithMetadata(
        string key,
        object value,
        bool isRequired = MetadataConstant.Value.Required.Default)
    {
        GuardKey(key);
        MetadataGuard.Value.Required(value, isRequired);

        this[key] = value;

        return this;
    }

    public IMetadataCollection WithMetadata(
        params KeyValuePair<string, object>[] parameters)
    {
        MetadataGuard.Parameter.Required(parameters, nameof(parameters));

        foreach (var parameter in ValidateParameters(parameters))
            WithMetadata(parameter.Key, parameter.Value);

        return this;
    }

    public IMetadataCollection WithMetadata(IMetadataCollection metadata)
    {
        MetadataGuard.Parameter.Required(metadata, nameof(metadata));

        if (ReferenceEquals(this, metadata))
            return this;

        foreach (var parameter in metadata)
            WithMetadata(parameter.Key, parameter.Value);

        return this;
    }

    #endregion

    #region Removal

    public IMetadataCollection WithoutMetadata()
    {
        Clear();
        return this;
    }

    public IMetadataCollection WithoutMetadata(string key)
    {
        GuardKey(key);

        Remove(key);

        return this;
    }

    public bool WithoutMetadata(string key, out object? value)
    {
        GuardKey(key);

        if (!TryGetValue(key, out value))
            return false;

        Remove(key);

        return true;
    }

    #endregion
}