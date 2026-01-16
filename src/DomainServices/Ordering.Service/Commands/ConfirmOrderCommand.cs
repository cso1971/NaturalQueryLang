namespace Ordering.Service.Commands;

public record ConfirmOrderCommand
{
    public required string OrderNumber { get; init; }
    public string? ConfirmedBy { get; init; }
}

