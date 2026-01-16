namespace Ordering.Service.Commands;

public record CancelOrderCommand
{
    public required string OrderNumber { get; init; }
    public string? CancelledBy { get; init; }
    public string? CancellationReason { get; init; }
}

