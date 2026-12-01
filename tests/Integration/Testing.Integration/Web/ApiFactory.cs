using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testing.Integration.Fixtures;

namespace Testing.Integration.Web;

public class ApiFactory<TProgram> : WebApplicationFactory<TProgram>
    where TProgram : class
{
    public PostgresFixture? Postgres { get; set; }

    public RabbitMqFixture? RabbitMq { get; set; }

    public RedisFixture? Redis { get; set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            ConfigureTestAuthentication(services);

            ConfigureTestServices(services);
        });
    }

    protected virtual void ConfigureTestAuthentication(
        IServiceCollection services)
    {
        // Keep the authentication setup from your previous implementation.
    }

    protected virtual void ConfigureTestServices(
        IServiceCollection services)
    {
        // Register fixture-backed dependencies here.
    }
}