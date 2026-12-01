# Testing.Functional

Reusable helpers for functional tests that exercise an ASP.NET Core application through its HTTP surface.

The library is intended to be referenced by application-specific projects such as `MyApp.Api.FunctionalTests`. It does not contain application-specific endpoints, seed data, or production service registrations.

## Contents

```text
Testing.Functional/
├── Authentication/
│   ├── TestIdentity.cs
│   └── TestIdentityHttpExtensions.cs
├── Data/
│   └── JsonTestData.cs
├── Helpers/
│   └── RetryHelper.cs
├── Http/
│   ├── FunctionalJson.cs
│   └── HttpClientExtensions.cs
├── Web/
│   ├── FunctionalTestBase.cs
│   └── FunctionalTestFactory.cs
├── GlobalUsings.cs
└── Testing.Functional.csproj
```

## 1. Reference the project

```bash
dotnet sln add tests/Shared/Testing.Functional/Testing.Functional.csproj

dotnet add tests/MyApp.Api.FunctionalTests/MyApp.Api.FunctionalTests.csproj \
  reference tests/Shared/Testing.Functional/Testing.Functional.csproj
```

The project currently targets `net9.0`. Align its target framework and ASP.NET Core package major version with your application. If your solution uses central package management, remove the `Version` attributes from this project's `PackageReference` entries and define those versions in `Directory.Packages.props`.

## 2. Create an application-specific factory

Use the factory to replace application services while retaining the real ASP.NET Core pipeline:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testing.Functional.Web;

namespace MyApp.Api.FunctionalTests;

public sealed class ApiFunctionalTestFactory : FunctionalTestFactory<Program>
{
    protected override void ConfigureFunctionalServices(IServiceCollection services)
    {
        // Replace application services here.
        // Example:
        // services.RemoveAll<IEmailSender>();
        // services.AddSingleton<IEmailSender, RecordingEmailSender>();
    }
}
```

If your API uses a top-level `Program` declaration, make it visible to the test assembly:

```csharp
public partial class Program { }
```

For minimal hosting, place that declaration in the API project's source code, not in the test project.

## 3. Write a functional test

```csharp
using Testing.Functional.Http;
using Testing.Functional.Web;
using Xunit;

namespace MyApp.Api.FunctionalTests;

public sealed class HealthTests :
    FunctionalTestBase<Program>,
    IClassFixture<ApiFunctionalTestFactory>
{
    public HealthTests(ApiFunctionalTestFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Health_endpoint_returns_success()
    {
        using var response = await Client.GetAsync("/health");
        response.EnsureSuccessStatusCode();
    }
}
```

`FunctionalTestBase<TProgram>` uses a factory supplied by xUnit and does not dispose that factory by default. xUnit owns and disposes the class fixture. The base class does dispose the `HttpClient` it creates.

For a factory created directly by a test class rather than supplied as an xUnit fixture, pass `ownsFactory: true` to the base constructor or manage the factory's lifetime yourself.

## 4. JSON request and response helpers

```csharp
using Testing.Functional.Http;

using var response = await Client.PostJsonAsync(
    "/api/orders",
    new CreateOrderRequest("SKU-123", 2));

await response.EnsureSuccessWithBodyAsync();
var order = await response.ReadJsonAsync<OrderResponse>();
```

Available helpers include `GetJsonAsync<T>`, `PostJsonAsync<T>`, `PutJsonAsync<T>`, `PatchJsonAsync<T>`, `ReadJsonAsync<T>`, and `EnsureSuccessWithBodyAsync`.

The helpers use `JsonSerializerDefaults.Web` (including camel-case JSON names). Use the normal `HttpClient` methods when you need custom serialization or unusual request content.

## 5. Test authentication headers

The identity header helper matches the `TestAuthHandler` convention from the companion `Testing.Integration` project (`X-Test-User` and `X-Test-Tenant`):

```csharp
using Testing.Functional.Authentication;

using var request = new HttpRequestMessage(HttpMethod.Get, "/api/profile")
    .WithTestIdentity(new TestIdentity("user-123", "tenant-456"));

using var response = await Client.SendAsync(request);
response.EnsureSuccessStatusCode();
```

These headers only authenticate requests when your API test authentication handler is configured to consume them. Do not trust or enable these headers in production environments. Prefer per-request headers when tests run concurrently with different identities; `UseTestIdentity` changes client-wide default headers.

## 6. Wait for an eventually consistent workflow

```csharp
using Testing.Functional.Helpers;

await RetryHelper.WaitUntilAsync(
    async token =>
    {
        using var response = await Client.GetAsync("/api/jobs/123", token);
        if (!response.IsSuccessStatusCode)
            return false;

        var job = await response.ReadJsonAsync<JobResponse>(token);
        return job?.Status == "Completed";
    },
    timeout: TimeSpan.FromSeconds(10),
    pollInterval: TimeSpan.FromMilliseconds(250));
```

The helper does not swallow exceptions raised by the condition. It throws `TimeoutException` when its timeout expires and preserves caller cancellation.

## 7. Load JSON test data

Set test-data files to copy to the test output directory:

```xml
<ItemGroup>
  <None Update="TestData/**/*" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

Then load them:

```csharp
using Testing.Functional.Data;

var data = JsonTestData.FromTestDataDirectory();
var request = await data.ReadAsync<CreateOrderRequest>("orders/create-order.json");
```

The loader resolves paths beneath the configured data directory and rejects paths that escape it.

## Design guidance

- Keep functional test classes and application-specific test scenarios in `MyApp.Api.FunctionalTests`, not in this shared library.
- Put Docker, PostgreSQL, RabbitMQ, and Redis lifecycle code in `Testing.Integration`. A functional test project can reference both shared projects when it needs real external infrastructure.
- Use `Testing.Functional` for HTTP clients, test-host setup, identity headers, JSON helpers, and workflow polling.
- Functional tests should exercise the real application pipeline; replace only dependencies that are intentionally outside the test boundary.
- Avoid sharing mutable test data between parallel tests. Use unique identifiers or isolate test data per test.
