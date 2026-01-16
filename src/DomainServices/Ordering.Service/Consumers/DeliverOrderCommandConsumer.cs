using MassTransit;
using DigitalTwin.ConsoleApp.Domain;
using DigitalTwin.ConsoleApp.Models.Orders;
using Ordering.Service.Commands;

namespace Ordering.Service.Consumers;

public class DeliverOrderCommandConsumer : IConsumer<DeliverOrderCommand>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<DeliverOrderCommandConsumer> _logger;

    public DeliverOrderCommandConsumer(
        IOrderService orderService,
        ILogger<DeliverOrderCommandConsumer> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DeliverOrderCommand> context)
    {
        _logger.LogInformation("Processing DeliverOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);

        try
        {
            var order = new Order
            {
                OrderNumber = context.Message.OrderNumber,
                Status = OrderStatus.Delivered,
                Version = 4
            };

            var orderDelivered = _orderService.Deliver(
                order,
                OrderStatus.Shipped,
                context.Message.DeliveredBy,
                context.Message.Signature,
                context.Message.DeliveryNotes);
            
            _logger.LogInformation("Order {OrderNumber} delivered successfully", context.Message.OrderNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing DeliverOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);
            throw;
        }
    }
}

