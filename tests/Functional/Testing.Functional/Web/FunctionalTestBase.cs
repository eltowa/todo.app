namespace Testing.Functional.Web;

/// <summary>
/// Base class for xUnit functional tests that exercise an ASP.NET Core app
/// through its HTTP surface.
/// </summary>
/// <remarks>
/// The factory is not disposed by default because it is commonly supplied by
/// an xUnit class or collection fixture. Set the <c>ownsFactory</c> constructor parameter
/// to <see langword="true"/> when the test class creates and owns the factory.
/// </remarks>
/// <typeparam name="TProgram">The application's entry-point type.</typeparam>
public abstract class FunctionalTestBase<TProgram> : IAsyncLifetime
    where TProgram : class
{
    private readonly WebApplicationFactory<TProgram> _factory;
    private readonly bool _ownsFactory;

    protected FunctionalTestBase(
        WebApplicationFactory<TProgram> factory,
        bool ownsFactory = false,
        WebApplicationFactoryClientOptions? clientOptions = null)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _ownsFactory = ownsFactory;

        Client = _factory.CreateClient(clientOptions ?? new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    /// <summary>Gets the HTTP client connected to the in-memory application.</summary>
    protected HttpClient Client { get; }

    /// <summary>Gets the underlying application factory for advanced test setup.</summary>
    protected WebApplicationFactory<TProgram> Factory => _factory;

    /// <summary>Runs optional asynchronous setup for an individual test.</summary>
    public virtual ValueTask InitializeAsync() => OnInitializeAsync();

    /// <summary>Runs optional asynchronous cleanup and releases owned resources.</summary>
    public virtual async ValueTask DisposeAsync()
    {
        try
        {
            await OnDisposeAsync().ConfigureAwait(false);
        }
        finally
        {
            Client.Dispose();

            if (_ownsFactory)
            {
                await _factory.DisposeAsync().ConfigureAwait(false);
            }

            GC.SuppressFinalize(this);
        }
    }

    /// <summary>Override to perform per-test asynchronous setup.</summary>
    protected virtual ValueTask OnInitializeAsync() => ValueTask.CompletedTask;

    /// <summary>Override to perform per-test asynchronous cleanup.</summary>
    protected virtual ValueTask OnDisposeAsync() => ValueTask.CompletedTask;
}
