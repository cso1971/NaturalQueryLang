using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using MassTransit;
using DigitalTwin.ConsoleApp.Domain;

var builder = Host.CreateApplicationBuilder(args);

// Registrazione dei servizi
builder.Services.AddScoped<IOrderService, OrderService>();

// Configurazione MassTransit con RabbitMQ
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitMqConfig = builder.Configuration.GetSection("RabbitMQ");
        var host = rabbitMqConfig["Host"] ?? "localhost";
        var port = int.Parse(rabbitMqConfig["Port"] ?? "5672");
        var virtualHost = rabbitMqConfig["VirtualHost"] ?? "/";
        var username = rabbitMqConfig["Username"] ?? "guest";
        var password = rabbitMqConfig["Password"] ?? "guest";

        cfg.Host(host, port, virtualHost, h =>
        {
            h.Username(username);
            h.Password(password);
        });

        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();

// Esempio di utilizzo del servizio registrato
using (var scope = host.Services.CreateScope())
{
    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
    
    // Qui puoi utilizzare orderService
    // Esempio: OrderProcessingHelper.ProcessOrders(orderService);
}

await host.RunAsync();

