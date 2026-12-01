namespace Testing.Functional.Web;

/// <summary>
/// A reusable ASP.NET Core test host factory.
/// Derive from this type to replace application services for functional tests.
/// </summary>
/// <typeparam name="TProgram">The application's entry-point type.</typeparam>
public class FunctionalTestFactory<TProgram> : WebApplicationFactory<TProgram>
    where TProgram : class
{
    /// <summary>
    /// Gets the environment used by the in-memory test host.
    /// Override this when the application expects a different environment name.
    /// </summary>
    protected virtual string EnvironmentName => "Testing";

    /// <summary>
    /// Configures the web host before the application is built.
    /// Override this to configure host-level settings.
    /// </summary>
    protected virtual void ConfigureFunctionalWebHost(IWebHostBuilder builder)
    {
    }

    /// <summary>
    /// Replaces or adds services after the application's registrations.
    /// Override this to replace external dependencies with test implementations.
    /// </summary>
    protected virtual void ConfigureFunctionalServices(IServiceCollection services)
    {
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(EnvironmentName);
        ConfigureFunctionalWebHost(builder);
        builder.ConfigureTestServices(ConfigureFunctionalServices);
    }

    /// <summary>
    /// Creates a client with redirects disabled by default so tests can assert
    /// redirect responses explicitly (for example, authentication redirects).
    /// </summary>
    public HttpClient CreateFunctionalClient(
        WebApplicationFactoryClientOptions? options = null)
    {
        options ??= new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        };

        return CreateClient(options);
    }
}
