using MassTransit;
using DigitalTwin.ConsoleApp.Domain;
using DigitalTwin.ConsoleApp.Models.Orders;
using Ordering.Service.Commands;

namespace Ordering.Service.Consumers;

public class CancelOrderCommandConsumer : IConsumer<CancelOrderCommand>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<CancelOrderCommandConsumer> _logger;

    public CancelOrderCommandConsumer(
        IOrderService orderService,
        ILogger<CancelOrderCommandConsumer> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<CancelOrderCommand> context)
    {
        _logger.LogInformation("Processing CancelOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);

        try
        {
            var order = new Order
            {
                OrderNumber = context.Message.OrderNumber,
                Status = OrderStatus.Cancelled,
                Version = 3
            };

            var orderCancelled = _orderService.Cancel(
                order,
                OrderStatus.Confirmed,
                context.Message.CancelledBy,
                context.Message.CancellationReason);
            
            _logger.LogInformation("Order {OrderNumber} cancelled successfully", context.Message.OrderNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing CancelOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);
            throw;
        }
    }
}

