# Testing.Unit

A small, framework-neutral class library containing reusable helpers for unit tests.
It deliberately does not depend on xUnit, NUnit, MSTest, or a mocking library.

## Target framework

The project currently targets `net9.0`. Change `TargetFramework` in
`Testing.Unit.csproj` (or use a shared `Directory.Build.props`) to match the
framework used by your solution.

## Included helpers

| Type | Purpose |
|---|---|
| `Testing.Unit.Time.ManualTimeProvider` | Deterministic UTC clock and monotonic timestamps; manually advanced by tests |
| `Testing.Unit.Identifiers.TestIds` | Random and deterministic test identifiers |
| `Testing.Unit.Builders.TestDataBuilder<T>` | Small fluent builder for test objects |
| `Testing.Unit.Async.AsyncWait` | Polls an asynchronous condition with a timeout and cancellation support |
| `Testing.Unit.IO.TemporaryDirectory` | Creates and cleans up a unique temporary directory |
| `Testing.Unit.Environment.EnvironmentVariableScope` | Temporarily sets an environment variable and restores its previous value |

## Add a reference

```bash
dotnet add tests/MyApp.Domain.UnitTests \
  reference tests/Shared/Testing.Unit/Testing.Unit.csproj
```

## Usage examples

### Manual time

```csharp
using Testing.Unit.Time;

var clock = new ManualTimeProvider(
    new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

var before = clock.GetUtcNow();
clock.Advance(TimeSpan.FromMinutes(15));
var after = clock.GetUtcNow();

// after is 15 minutes later than before.
```

Inject `TimeProvider` into application services rather than calling
`DateTime.UtcNow` directly:

```csharp
public sealed class ExpirationService(TimeProvider timeProvider)
{
    public bool IsExpired(DateTimeOffset expiresAt) =>
        timeProvider.GetUtcNow() >= expiresAt;
}
```

### Test-data builder

```csharp
using Testing.Unit.Builders;

var builder = new TestDataBuilder<Customer>(
    () => new Customer { Name = "Default", IsActive = true });

var customer = builder
    .With(x => x.Name = "Ada")
    .With(x => x.IsActive = false)
    .Build();
```

### Deterministic identifiers

```csharp
using Testing.Unit.Identifiers;

var id1 = TestIds.DeterministicGuid("customer-42", "customers");
var id2 = TestIds.DeterministicGuid("customer-42", "customers");

// id1 and id2 are equal.
```

### Wait for an asynchronous condition

```csharp
using Testing.Unit.Async;

await AsyncWait.UntilAsync(
    async cancellationToken =>
    {
        var state = await repository.GetStateAsync(cancellationToken);
        return state == JobState.Completed;
    },
    timeout: TimeSpan.FromSeconds(5),
    pollingInterval: TimeSpan.FromMilliseconds(100),
    cancellationToken);
```

### Temporary files

```csharp
using Testing.Unit.IO;

await using var directory = new TemporaryDirectory();
var filePath = Path.Combine(directory.Path, "sample.txt");
await File.WriteAllTextAsync(filePath, "test data");

// The directory and its contents are removed when the scope ends.
```

### Environment variable scope

```csharp
using Testing.Unit.Environment;

using var variable = new EnvironmentVariableScope(
    "MYAPP_MODE",
    "Testing");

// MYAPP_MODE is restored to its original value when disposed.
```

## Design notes

- The library intentionally contains no framework-specific assertions. Use the assertion
  library already adopted by each test project.
- `ManualTimeProvider` supports reading and advancing time, but does not schedule timer
  callbacks. For tests involving `Task.Delay` with a `TimeProvider`, `PeriodicTimer`, or
  `TimeProvider.CreateTimer`, use a timer-capable fake provider such as the
  `FakeTimeProvider` package from `Microsoft.Extensions.TimeProvider.Testing`.
- Environment variables are process-wide. Do not run tests that mutate the same environment
  variable in parallel.
- `AsyncWait` is intended for genuinely asynchronous state changes, not as a replacement
  for deterministic unit tests. Prefer direct synchronization where possible.
