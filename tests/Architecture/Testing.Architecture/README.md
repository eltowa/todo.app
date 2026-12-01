# Testing.Architecture

Reusable architecture-testing helpers for .NET solutions. The project wraps [NetArchTest.Rules](https://www.nuget.org/packages/NetArchTest.Rules) and provides framework-independent assertions, assembly selection helpers, and common rule factories.

> **Design boundary:** this is a shared helper library. Put your actual `[Fact]`, `[Test]`, or `[TestMethod]` architecture tests in an application-specific test project such as `MyApp.ArchitectureTests`.

## Contents

```text
Testing.Architecture/
├── Assemblies/
│   └── ArchitectureAssemblies.cs
├── Assertions/
│   └── ArchitectureRuleAssertions.cs
├── Exceptions/
│   └── ArchitectureViolationException.cs
├── Rules/
│   └── ArchitectureRules.cs
├── GlobalUsings.cs
├── Testing.Architecture.csproj
└── README.md
```

## 1. Add the project to your solution

```bash
dotnet sln add tests/Shared/Testing.Architecture/Testing.Architecture.csproj

dotnet add tests/MyApp.ArchitectureTests reference \
  tests/Shared/Testing.Architecture/Testing.Architecture.csproj
```

The project targets `net9.0`. Change `TargetFramework` to the framework used by your solution if needed.

## 2. Add the test framework to the architecture-test project

For xUnit v2, for example:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.NET.Test.Sdk" />
  <PackageReference Include="xunit" />
  <PackageReference Include="xunit.runner.visualstudio" />
  <ProjectReference Include="..\Shared\Testing.Architecture\Testing.Architecture.csproj" />
</ItemGroup>
```

If you use central package management, put package versions in `Directory.Packages.props` and omit `Version` attributes in project files. `NetArchTest.Rules` 1.3.2 is referenced by this helper project and flows transitively to its consumers.

## 3. Create application-specific architecture tests

Example assumes these production projects/namespaces:

- `MyApp.Domain`
- `MyApp.Application`
- `MyApp.Infrastructure`
- `MyApp.Api`

Create `MyApp.ArchitectureTests/LayerDependencyTests.cs`:

```csharp
using MyApp.Domain;
using MyApp.Application;
using MyApp.Infrastructure;
using NetArchTest.Rules;
using Testing.Architecture.Assertions;
using Testing.Architecture.Assemblies;
using Testing.Architecture.Rules;
using Xunit;

namespace MyApp.ArchitectureTests;

public sealed class LayerDependencyTests
{
    private static readonly Assembly DomainAssembly =
        ArchitectureAssemblies.FromMarker<DomainAssemblyMarker>();

    private static readonly Assembly ApplicationAssembly =
        ArchitectureAssemblies.FromMarker<ApplicationAssemblyMarker>();

    private static readonly Assembly InfrastructureAssembly =
        ArchitectureAssemblies.FromMarker<InfrastructureAssemblyMarker>();

    [Fact]
    public void Domain_MustNotDependOn_ApplicationOrInfrastructure()
    {
        var result = ArchitectureRules.MustNotDependOn(
            DomainAssembly,
            "MyApp.Domain",
            "MyApp.Application",
            "MyApp.Infrastructure",
            "Microsoft.AspNetCore",
            "Microsoft.EntityFrameworkCore");

        ArchitectureRuleAssertions.AssertSuccessful(
            result,
            ruleName: "Domain dependency boundary",
            rationale: "The domain layer must remain independent of application, infrastructure, and framework concerns.");
    }

    [Fact]
    public void Application_MustNotDependOn_InfrastructureOrApi()
    {
        var result = ArchitectureRules.MustNotDependOn(
            ApplicationAssembly,
            "MyApp.Application",
            "MyApp.Infrastructure",
            "MyApp.Api");

        ArchitectureRuleAssertions.AssertSuccessful(
            result,
            ruleName: "Application dependency boundary",
            rationale: "Application use cases should depend on abstractions, not outer layers.");
    }

    [Fact]
    public void Infrastructure_MustNotDependOn_Api()
    {
        var result = ArchitectureRules.MustNotDependOn(
            InfrastructureAssembly,
            "MyApp.Infrastructure",
            "MyApp.Api");

        ArchitectureRuleAssertions.AssertSuccessful(
            result,
            ruleName: "Infrastructure dependency boundary");
    }
}
```

Replace the marker types and namespace strings with your own. A marker can be any stable type in the target project, such as `DependencyInjection`, `DomainEntity`, or an `AssemblyMarker` class that you add specifically for this purpose.

## 4. Use NetArchTest directly for specialized rules

The helper library does not try to encode every architecture convention. Use NetArchTest's fluent API directly when a rule is specific to your application:

```csharp
using NetArchTest.Rules;
using Testing.Architecture.Assertions;
using Xunit;

[Fact]
public void DomainEvents_ShouldBeSealed()
{
    var result = Types.InAssembly(DomainAssembly)
        .That()
        .ResideInNamespaceStartingWith("MyApp.Domain.Events")
        .And()
        .AreClasses()
        .Should()
        .BeSealed()
        .GetResult();

    ArchitectureRuleAssertions.AssertSuccessful(
        result,
        ruleName: "Domain event types must be sealed");
}
```

## 5. More examples

### Interfaces should use an `I` prefix

```csharp
var result = ArchitectureRules.InterfacesInNamespaceMustStartWith(
    ApplicationAssembly,
    "MyApp.Application.Abstractions");

ArchitectureRuleAssertions.AssertSuccessful(
    result,
    "Application abstraction interface naming");
```

### Classes in a namespace should be sealed

```csharp
var result = ArchitectureRules.ClassesInNamespaceMustBeSealed(
    DomainAssembly,
    "MyApp.Domain.Events");

ArchitectureRuleAssertions.AssertSuccessful(
    result,
    "Domain event classes must be sealed");
```

### Report a result using your test framework's own assertion

If you prefer xUnit's `Assert.True`, you can use the message builder:

```csharp
var result = Types.InAssembly(DomainAssembly)
    .That()
    .ResideInNamespaceStartingWith("MyApp.Domain")
    .ShouldNot()
    .HaveDependencyOn("MyApp.Infrastructure")
    .GetResult();

Assert.True(
    result.IsSuccessful,
    ArchitectureRuleAssertions.BuildFailureMessage(
        "Domain must not depend on Infrastructure",
        result.FailingTypeNames));
```

## 6. Recommended initial rules

Start with a small set of rules that protect important boundaries:

1. Domain must not depend on Application, Infrastructure, API, or infrastructure frameworks.
2. Application must not depend on Infrastructure or API.
3. Infrastructure must not depend on API.
4. Controllers/endpoints must not directly depend on persistence implementation namespaces.
5. Domain event/value-object classes should follow the conventions your team actually relies on.

Avoid rules that merely enforce personal style or create frequent noisy failures. Architecture tests should protect meaningful design decisions.

## Notes

- `ArchitectureRuleAssertions` throws `ArchitectureViolationException`, so it works with xUnit, NUnit, MSTest, and other frameworks without referencing any of them.
- Failure messages include `FailingTypeNames` from NetArchTest so the CI output identifies offending types.
- Namespace prefixes are intentionally supplied by the consuming architecture-test project; the shared helper does not assume your solution's namespace layout.
- `NetArchTest.Rules` is a mature but infrequently released package. Pin and review dependencies according to your organization's package-update and security process.
