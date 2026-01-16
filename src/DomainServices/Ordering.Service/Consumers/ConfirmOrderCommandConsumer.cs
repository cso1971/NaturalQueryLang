using MassTransit;
using DigitalTwin.ConsoleApp.Domain;
using DigitalTwin.ConsoleApp.Models.Orders;
using Ordering.Service.Commands;

namespace Ordering.Service.Consumers;

public class ConfirmOrderCommandConsumer : IConsumer<ConfirmOrderCommand>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<ConfirmOrderCommandConsumer> _logger;

    public ConfirmOrderCommandConsumer(
        IOrderService orderService,
        ILogger<ConfirmOrderCommandConsumer> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ConfirmOrderCommand> context)
    {
        _logger.LogInformation("Processing ConfirmOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);

        try
        {
            // In un'applicazione reale, recupereresti l'ordine da un repository
            // Per ora, creiamo un ordine di esempio con lo stato corretto
            var order = new Order
            {
                OrderNumber = context.Message.OrderNumber,
                Status = OrderStatus.Confirmed,
                Version = 2
            };

            var orderConfirmed = _orderService.Confirm(order, OrderStatus.Pending, context.Message.ConfirmedBy);
            
            _logger.LogInformation("Order {OrderNumber} confirmed successfully", context.Message.OrderNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing ConfirmOrderCommand for OrderNumber: {OrderNumber}", context.Message.OrderNumber);
            throw;
        }
    }
}

