using MassTransit;
using DigitalTwin.ConsoleApp.Domain;
using DigitalTwin.ConsoleApp.Models.Orders;
using Ordering.Service.Commands;

namespace Ordering.Service.Consumers;

public class ShipOrderCommandConsumer : IConsumer<ShipOrderCommand>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<ShipOrderCommandConsumer> _logger;

    public ShipOrderCommandConsumer(
        IOrderService orderService,
        ILogger<ShipOrderCommandConsumer> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ShipOrderCommand> context)
    {
        _logger.LogInformation("Processing ShipOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);

        try
        {
            var order = new Order
            {
                OrderNumber = context.Message.OrderNumber,
                Status = OrderStatus.Shipped,
                Version = 3
            };

            var orderShipped = _orderService.Ship(
                order,
                OrderStatus.Confirmed,
                context.Message.ShippedBy,
                context.Message.TrackingNumber,
                context.Message.Carrier);
            
            _logger.LogInformation("Order {OrderNumber} shipped successfully", context.Message.OrderNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing ShipOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);
            throw;
        }
    }
}

