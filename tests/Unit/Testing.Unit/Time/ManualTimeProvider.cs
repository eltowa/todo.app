namespace Testing.Unit.Time;

/// <summary>
/// A manually advanced <see cref="TimeProvider"/> for tests involving the
/// current time or elapsed-time measurements.
/// </summary>
/// <remarks>
/// <para>
/// The clock advances only when <see cref="Advance(TimeSpan)"/> is called.
/// Its timestamp is monotonic and advances by the same amount as UTC time.
/// </para>
/// <para>
/// This implementation is intended for code that reads time through
/// <see cref="TimeProvider.GetUtcNow"/> or <see cref="TimeProvider.GetTimestamp"/>.
/// It does not implement scheduled timer callbacks. Use a timer-capable fake
/// time provider when testing <see cref="Task.Delay(TimeSpan, TimeProvider, CancellationToken)"/>,
/// <see cref="System.Threading.PeriodicTimer"/>, or code that calls
/// <see cref="TimeProvider.CreateTimer(TimerCallback, object?, TimeSpan, TimeSpan)"/>.
/// </para>
/// </remarks>
public sealed class ManualTimeProvider : TimeProvider
{
    private readonly object _sync = new();
    private readonly TimeZoneInfo _localTimeZone;
    private DateTimeOffset _utcNow;
    private long _timestampTicks;

    /// <summary>
    /// Creates a clock starting at the specified UTC instant.
    /// </summary>
    /// <param name="initialUtcNow">Initial instant. The offset is normalized to UTC.</param>
    /// <param name="localTimeZone">Time zone used by local-time conversions.</param>
    public ManualTimeProvider(
        DateTimeOffset initialUtcNow,
        TimeZoneInfo? localTimeZone = null)
    {
        _utcNow = initialUtcNow.ToUniversalTime();
        _localTimeZone = localTimeZone ?? TimeZoneInfo.Utc;
    }

    /// <summary>
    /// Gets the configured local time zone.
    /// </summary>
    public override TimeZoneInfo LocalTimeZone => _localTimeZone;

    /// <summary>
    /// Gets the monotonic timestamp frequency in ticks per second.
    /// </summary>
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    /// <summary>
    /// Gets the current UTC instant.
    /// </summary>
    public override DateTimeOffset GetUtcNow()
    {
        lock (_sync)
        {
            return _utcNow;
        }
    }

    /// <summary>
    /// Gets the current monotonic timestamp.
    /// </summary>
    public override long GetTimestamp()
    {
        lock (_sync)
        {
            return _timestampTicks;
        }
    }

    /// <summary>
    /// Moves the clock forward by the specified duration.
    /// </summary>
    /// <param name="amount">Amount of time to advance; must be non-negative.</param>
    public void Advance(TimeSpan amount)
    {
        if (amount < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                amount,
                "A manual clock cannot be advanced by a negative duration.");
        }

        lock (_sync)
        {
            _utcNow = _utcNow.Add(amount);
            _timestampTicks = checked(_timestampTicks + amount.Ticks);
        }
    }
}
