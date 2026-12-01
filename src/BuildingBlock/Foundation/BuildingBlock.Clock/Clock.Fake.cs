using BuildingBlock.Clock.Abstractions;

namespace BuildingBlock.Clock.Core;

internal sealed class FakeClock : IClock
{
    private DateTimeOffset _now;

    public FakeClock(DateTimeOffset? initialTime = null)
    {
        _now = initialTime ?? DateTimeOffset.UtcNow;
    }

    public DateTimeOffset UtcNow => _now;
    public DateTimeOffset Now => _now.ToLocalTime();

    public void Advance(TimeSpan amount) => _now = _now.Add(amount);
    public void Set(DateTimeOffset newTime) => _now = newTime;
}