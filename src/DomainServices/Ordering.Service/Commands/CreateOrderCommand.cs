namespace Ordering.Service.Commands;

public record CreateOrderCommand
{
    public required string OrderNumber { get; init; }
    public required string CustomerId { get; init; }
    public required List<OrderItemDto> Items { get; init; }
    public decimal TotalAmount { get; init; }
    public string? Notes { get; init; }
}

public record OrderItemDto
{
    public required string ProductId { get; init; }
    public required string ProductName { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

