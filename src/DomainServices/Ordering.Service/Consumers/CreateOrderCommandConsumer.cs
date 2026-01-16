using MassTransit;
using DigitalTwin.ConsoleApp.Domain;
using DigitalTwin.ConsoleApp.Models.Orders;
using Ordering.Service.Commands;

namespace Ordering.Service.Consumers;

public class CreateOrderCommandConsumer : IConsumer<CreateOrderCommand>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<CreateOrderCommandConsumer> _logger;

    public CreateOrderCommandConsumer(
        IOrderService orderService,
        ILogger<CreateOrderCommandConsumer> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<CreateOrderCommand> context)
    {
        _logger.LogInformation("Processing CreateOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);

        try
        {
            // Mappare il comando a un oggetto Order del dominio
            var order = new Order
            {
                OrderNumber = context.Message.OrderNumber,
                CustomerId = context.Message.CustomerId,
                Status = OrderStatus.Pending,
                TotalAmount = context.Message.TotalAmount,
                Items = context.Message.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList(),
                CreatedAt = DateTime.UtcNow,
                Version = 1
            };

            var orderCreated = _orderService.Create(order);
            
            _logger.LogInformation("Order {OrderNumber} created successfully", context.Message.OrderNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing CreateOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);
            throw;
        }
    }
}

