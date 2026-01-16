namespace Ordering.Service.Commands;

public record ShipOrderCommand
{
    public required string OrderNumber { get; init; }
    public string? ShippedBy { get; init; }
    public string? TrackingNumber { get; init; }
    public string? Carrier { get; init; }
}

