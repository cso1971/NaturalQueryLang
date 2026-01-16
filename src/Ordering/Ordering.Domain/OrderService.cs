using DigitalTwin.ConsoleApp.Models.Orders;
using DigitalTwin.ConsoleApp.Models.Orders.Events;

namespace DigitalTwin.ConsoleApp.Domain;

public class OrderService : IOrderService
{
    public Task<OrderCreated> CreateAsync(Order order, CancellationToken cancellationToken = default)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        var orderCreated = order.ToOrderCreated();
        return Task.FromResult(orderCreated);
    }

    public OrderCreated Create(Order order)
    {
        return CreateAsync(order).GetAwaiter().GetResult();
    }

    public Task<OrderConfirmed> ConfirmAsync(Order order, OrderStatus? previousStatus = null, string? confirmedBy = null, CancellationToken cancellationToken = default)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        if (order.Status != OrderStatus.Confirmed)
            throw new InvalidOperationException($"L'ordine {order.OrderNumber} non è nello stato Confirmed. Stato attuale: {order.Status}");

        var orderConfirmed = order.ToOrderConfirmed(previousStatus);
        
        if (!string.IsNullOrWhiteSpace(confirmedBy))
        {
            orderConfirmed = orderConfirmed with { ConfirmedBy = confirmedBy };
        }

        return Task.FromResult(orderConfirmed);
    }

    public OrderConfirmed Confirm(Order order, OrderStatus? previousStatus = null, string? confirmedBy = null)
    {
        return ConfirmAsync(order, previousStatus, confirmedBy).GetAwaiter().GetResult();
    }

    public Task<OrderShipped> ShipAsync(
        Order order, 
        OrderStatus? previousStatus = null, 
        string? shippedBy = null,
        string? trackingNumber = null, 
        string? carrier = null,
        CancellationToken cancellationToken = default)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        if (order.Status != OrderStatus.Shipped)
            throw new InvalidOperationException($"L'ordine {order.OrderNumber} non è nello stato Shipped. Stato attuale: {order.Status}");

        var orderShipped = order.ToOrderShipped(previousStatus, trackingNumber, carrier);
        
        if (!string.IsNullOrWhiteSpace(shippedBy))
        {
            orderShipped = orderShipped with { ShippedBy = shippedBy };
        }

        return Task.FromResult(orderShipped);
    }

    public OrderShipped Ship(
        Order order, 
        OrderStatus? previousStatus = null, 
        string? shippedBy = null,
        string? trackingNumber = null, 
        string? carrier = null)
    {
        return ShipAsync(order, previousStatus, shippedBy, trackingNumber, carrier).GetAwaiter().GetResult();
    }

    public Task<OrderDelivered> DeliverAsync(
        Order order, 
        OrderStatus? previousStatus = null, 
        string? deliveredBy = null,
        string? signature = null, 
        string? deliveryNotes = null,
        CancellationToken cancellationToken = default)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        if (order.Status != OrderStatus.Delivered)
            throw new InvalidOperationException($"L'ordine {order.OrderNumber} non è nello stato Delivered. Stato attuale: {order.Status}");

        var orderDelivered = order.ToOrderDelivered(previousStatus, signature, deliveryNotes);
        
        if (!string.IsNullOrWhiteSpace(deliveredBy))
        {
            orderDelivered = orderDelivered with { DeliveredBy = deliveredBy };
        }

        return Task.FromResult(orderDelivered);
    }

    public OrderDelivered Deliver(
        Order order, 
        OrderStatus? previousStatus = null, 
        string? deliveredBy = null,
        string? signature = null, 
        string? deliveryNotes = null)
    {
        return DeliverAsync(order, previousStatus, deliveredBy, signature, deliveryNotes).GetAwaiter().GetResult();
    }

    public Task<OrderCancelled> CancelAsync(
        Order order, 
        OrderStatus previousStatus, 
        string? cancelledBy = null,
        string? cancellationReason = null,
        CancellationToken cancellationToken = default)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        if (order.Status != OrderStatus.Cancelled)
            throw new InvalidOperationException($"L'ordine {order.OrderNumber} non è nello stato Cancelled. Stato attuale: {order.Status}");

        var orderCancelled = order.ToOrderCancelled(previousStatus, cancellationReason);
        
        if (!string.IsNullOrWhiteSpace(cancelledBy))
        {
            orderCancelled = orderCancelled with { CancelledBy = cancelledBy };
        }

        return Task.FromResult(orderCancelled);
    }

    public OrderCancelled Cancel(
        Order order, 
        OrderStatus previousStatus, 
        string? cancelledBy = null,
        string? cancellationReason = null)
    {
        return CancelAsync(order, previousStatus, cancelledBy, cancellationReason).GetAwaiter().GetResult();
    }
}

