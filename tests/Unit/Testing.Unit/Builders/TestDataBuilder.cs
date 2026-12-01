namespace Testing.Unit.Builders;

/// <summary>
/// A small, framework-neutral base for fluent test-data builders.
/// </summary>
/// <typeparam name="T">Type of object being built.</typeparam>
/// <remarks>
/// Each call to <see cref="Build"/> invokes the factory and then applies the
/// configured actions to the new instance. The builder can therefore be reused
/// to create multiple independent objects, provided the factory returns a new
/// instance each time.
/// </remarks>
public sealed class TestDataBuilder<T>
{
    private readonly Func<T> _factory;
    private readonly List<Action<T>> _configurations = [];

    /// <summary>
    /// Creates a builder using the supplied object factory.
    /// </summary>
    public TestDataBuilder(Func<T> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
    }

    /// <summary>
    /// Adds a configuration action applied to every object produced by this builder.
    /// </summary>
    public TestDataBuilder<T> With(Action<T> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        _configurations.Add(configure);
        return this;
    }

    /// <summary>
    /// Creates a new object and applies all configured actions in registration order.
    /// </summary>
    public T Build()
    {
        var instance = _factory();

        if (instance is null)
        {
            throw new InvalidOperationException(
                $"The factory for {typeof(T).FullName} returned null.");
        }

        foreach (var configure in _configurations)
        {
            configure(instance);
        }

        return instance;
    }
}
