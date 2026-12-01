namespace BuildingBlock.Clock.Unit.Test.Extensions;

/// <summary>Tests for <see cref="SystemExtensions"/>.</summary>
public sealed class SystemExtensionsTests
{
    [Fact]
    public void AddClockSystem_WithNullServices_ShouldThrowArgumentNullException()
    {
        IServiceCollection services = null!;

        var act = () => services.AddClockSystem();

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("services");
    }

    [Fact]
    public void AddClockSystem_ShouldRegisterTimeProvider()
    {
        var services = new ServiceCollection();

        services.AddClockSystem();

        var provider = services.BuildServiceProvider();
        var timeProvider = provider.GetRequiredService<TimeProvider>();

        timeProvider.Should().Be(TimeProvider.System);
    }

    [Fact]
    public void AddClockSystem_ShouldRegisterIClockAsSingleton()
    {
        var services = new ServiceCollection();

        services.AddClockSystem();

        var provider = services.BuildServiceProvider();
        var clock1 = provider.GetRequiredService<IClock>();
        var clock2 = provider.GetRequiredService<IClock>();

        clock1.Should().BeSameAs(clock2);
        clock1.Should().BeOfType<SystemClock>();
    }

    [Fact]
    public void AddClockSystem_ShouldRegisterSystemClockWithSystemTimeProvider()
    {
        var services = new ServiceCollection();

        services.AddClockSystem();

        var provider = services.BuildServiceProvider();
        var clock = provider.GetRequiredService<IClock>();

        clock.UtcNow.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void AddClockSystem_CalledTwice_ShouldNotDuplicateRegistrations()
    {
        var services = new ServiceCollection();

        services.AddClockSystem();
        services.AddClockSystem();

        var descriptorCount = services.Count(d => d.ServiceType == typeof(IClock));

        descriptorCount.Should().Be(1);
    }

    [Fact]
    public void AddClockSystem_WithExistingTimeProvider_ShouldKeepExisting()
    {
        var services = new ServiceCollection();
        var customTimeProvider = new FakeTimeProvider(new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero));

        services.AddSingleton<TimeProvider>(customTimeProvider);
        services.AddClockSystem();

        var provider = services.BuildServiceProvider();
        var timeProvider = provider.GetRequiredService<TimeProvider>();

        timeProvider.Should().BeSameAs(customTimeProvider);
    }

    [Fact]
    public void AddClockSystem_WithExistingClock_ShouldKeepExisting()
    {
        var services = new ServiceCollection();
        var customClock = new FakeClock(new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero));

        services.AddSingleton<IClock>(customClock);
        services.AddClockSystem();

        var provider = services.BuildServiceProvider();
        var clock = provider.GetRequiredService<IClock>();

        clock.Should().BeSameAs(customClock);
    }

    [Fact]
    public void AddClockSystem_ShouldReturnSameServiceCollection()
    {
        var services = new ServiceCollection();

        var result = services.AddClockSystem();

        result.Should().BeSameAs(services);
    }
}