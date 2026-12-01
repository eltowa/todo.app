namespace BuildingBlock.Contracts.Unit.Test;

#region Events

internal sealed record OrderPlacedEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
}

#endregion
