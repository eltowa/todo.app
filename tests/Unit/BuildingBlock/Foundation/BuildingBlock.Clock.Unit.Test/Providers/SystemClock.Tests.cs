using Microsoft.Extensions.Time.Testing;

namespace BuildingBlock.Clock.Unit.Test.Providers;

/// <summary>Tests for <see cref="SystemClock"/>.</summary>
public sealed class SystemClockTests
{
    [Fact]
    public void Constructor_WithNullTimeProvider_ShouldThrowArgumentNullException()
    {
        var act = () => new SystemClock(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("timeProvider");
    }

    [Fact]
    public void UtcNow_ShouldReturnTimeFromProvider()
    {
        var fakeTime = new DateTimeOffset(2024, 1, 15, 10, 30, 0, TimeSpan.Zero);
        var timeProvider = new FakeTimeProvider(fakeTime);
        var clock = new SystemClock(timeProvider);

        clock.UtcNow.Should().Be(fakeTime);
    }

    [Fact]
    public void Today_ShouldReturnDatePartOfUtcNow()
    {
        var fakeTime = new DateTimeOffset(2024, 1, 15, 10, 30, 0, TimeSpan.Zero);
        var timeProvider = new FakeTimeProvider(fakeTime);
        var clock = new SystemClock(timeProvider);

        clock.Today.Should().Be(new DateOnly(2024, 1, 15));
    }

    [Fact]
    public void Today_WithLateEveningUtc_ShouldReturnCorrectDate()
    {
        var fakeTime = new DateTimeOffset(2024, 1, 15, 23, 59, 59, TimeSpan.Zero);
        var timeProvider = new FakeTimeProvider(fakeTime);
        var clock = new SystemClock(timeProvider);

        clock.Today.Should().Be(new DateOnly(2024, 1, 15));
    }

    [Fact]
    public void Today_WithMidnightUtc_ShouldReturnNextDate()
    {
        var fakeTime = new DateTimeOffset(2024, 1, 16, 0, 0, 0, TimeSpan.Zero);
        var timeProvider = new FakeTimeProvider(fakeTime);
        var clock = new SystemClock(timeProvider);

        clock.Today.Should().Be(new DateOnly(2024, 1, 16));
    }

    [Fact]
    public void UtcNow_ShouldReflectProviderChanges()
    {
        var initialTime = new DateTimeOffset(2024, 1, 15, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new FakeTimeProvider(initialTime);
        var clock = new SystemClock(timeProvider);

        clock.UtcNow.Should().Be(initialTime);

        var laterTime = initialTime.AddHours(2);
        timeProvider.SetUtcNow(laterTime);

        clock.UtcNow.Should().Be(laterTime);
    }

    [Fact]
    public void Today_ShouldReflectProviderChanges()
    {
        var initialTime = new DateTimeOffset(2024, 1, 15, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new FakeTimeProvider(initialTime);
        var clock = new SystemClock(timeProvider);

        clock.Today.Should().Be(new DateOnly(2024, 1, 15));

        var nextDay = initialTime.AddDays(1);
        timeProvider.SetUtcNow(nextDay);

        clock.Today.Should().Be(new DateOnly(2024, 1, 16));
    }

    [Fact]
    public void MultipleInstances_WithSameProvider_ShouldReturnSameTime()
    {
        var fakeTime = new DateTimeOffset(2024, 1, 15, 10, 30, 0, TimeSpan.Zero);
        var timeProvider = new FakeTimeProvider(fakeTime);
        var clock1 = new SystemClock(timeProvider);
        var clock2 = new SystemClock(timeProvider);

        clock1.UtcNow.Should().Be(clock2.UtcNow);
        clock1.Today.Should().Be(clock2.Today);
    }
}