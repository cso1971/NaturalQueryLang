namespace Ordering.Service.Commands;

public record DeliverOrderCommand
{
    public required string OrderNumber { get; init; }
    public string? DeliveredBy { get; init; }
    public string? Signature { get; init; }
    public string? DeliveryNotes { get; init; }
}

