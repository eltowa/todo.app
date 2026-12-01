namespace BuildingBlock.Clock.Unit.Test.Core;

/// <summary>Tests for <see cref="FakeClock"/>.</summary>
public sealed class FakeClockTests
{
    [Fact]
    public void Constructor_WithNoArgument_ShouldInitializeWithCurrentUtcTime()
    {
        var before = DateTimeOffset.UtcNow;
        var clock = new FakeClock();
        var after = DateTimeOffset.UtcNow;

        clock.UtcNow.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Fact]
    public void Constructor_WithInitialTime_ShouldUseProvidedTime()
    {
        var initialTime = new DateTimeOffset(2024, 6, 15, 14, 30, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        clock.UtcNow.Should().Be(initialTime);
    }

    [Fact]
    public void UtcNow_ShouldReturnCurrentTime()
    {
        var initialTime = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        clock.UtcNow.Should().Be(initialTime);
    }

    [Fact]
    public void Now_ShouldReturnLocalTimeEquivalent()
    {
        var initialTime = new DateTimeOffset(2024, 1, 1, 12, 0, 0, TimeSpan.FromHours(5));
        var clock = new FakeClock(initialTime);

        clock.Now.Should().Be(initialTime.ToLocalTime());
    }

    [Fact]
    public void Advance_ShouldMoveTimeForward()
    {
        var initialTime = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        clock.Advance(TimeSpan.FromHours(1));

        clock.UtcNow.Should().Be(initialTime.AddHours(1));
    }

    [Fact]
    public void Advance_WithNegativeTimeSpan_ShouldMoveTimeBackward()
    {
        var initialTime = new DateTimeOffset(2024, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        clock.Advance(TimeSpan.FromHours(-2));

        clock.UtcNow.Should().Be(initialTime.AddHours(-2));
    }

    [Fact]
    public void Advance_WithZero_ShouldNotChangeTime()
    {
        var initialTime = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        clock.Advance(TimeSpan.Zero);

        clock.UtcNow.Should().Be(initialTime);
    }

    [Fact]
    public void Set_ShouldChangeTimeToSpecifiedValue()
    {
        var initialTime = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var newTime = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        clock.Set(newTime);

        clock.UtcNow.Should().Be(newTime);
    }

    [Fact]
    public void MultipleAdvances_ShouldAccumulate()
    {
        var initialTime = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        clock.Advance(TimeSpan.FromHours(1));
        clock.Advance(TimeSpan.FromMinutes(30));
        clock.Advance(TimeSpan.FromSeconds(45));

        clock.UtcNow.Should().Be(initialTime.AddHours(1).AddMinutes(30).AddSeconds(45));
    }

    [Fact]
    public void SetAfterAdvance_ShouldOverridePreviousTime()
    {
        var initialTime = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        clock.Advance(TimeSpan.FromDays(10));
        clock.Set(new DateTimeOffset(2023, 1, 1, 0, 0, 0, TimeSpan.Zero));

        clock.UtcNow.Should().Be(new DateTimeOffset(2023, 1, 1, 0, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public void ImplementsIClock_ShouldBeAssignable()
    {
        var clock = new FakeClock();

        clock.Should().BeAssignableTo<IClock>();
    }

    [Fact]
    public void Today_ShouldReturnDatePartOfUtcNow()
    {
        var initialTime = new DateTimeOffset(2024, 3, 15, 10, 30, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        ((IClock)clock).Today.Should().Be(new DateOnly(2024, 3, 15));
    }

    [Fact]
    public void Today_ShouldUpdateAfterAdvance()
    {
        var initialTime = new DateTimeOffset(2024, 3, 15, 10, 30, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        ((IClock)clock).Today.Should().Be(new DateOnly(2024, 3, 15));

        clock.Advance(TimeSpan.FromDays(1));

        ((IClock)clock).Today.Should().Be(new DateOnly(2024, 3, 16));
    }

    [Fact]
    public void Today_ShouldUpdateAfterSet()
    {
        var initialTime = new DateTimeOffset(2024, 3, 15, 10, 30, 0, TimeSpan.Zero);
        var clock = new FakeClock(initialTime);

        clock.Set(new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero));

        ((IClock)clock).Today.Should().Be(new DateOnly(2025, 1, 1));
    }
}