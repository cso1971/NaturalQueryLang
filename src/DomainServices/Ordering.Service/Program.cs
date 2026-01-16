using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MassTransit;
using OpenTelemetry;
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;
using OpenTelemetry.Exporter;
using DigitalTwin.ConsoleApp.Domain;
using Ordering.Service.Consumers;

var builder = Host.CreateApplicationBuilder(args);

// Configurazione OpenTelemetry per Jaeger
var jaegerConfig = builder.Configuration.GetSection("Jaeger");
var serviceName = jaegerConfig["ServiceName"] ?? "Ordering.Service";
var jaegerHost = jaegerConfig["AgentHost"] ?? "localhost";
var jaegerPort = int.Parse(jaegerConfig["AgentPort"] ?? "6831");

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource
        .AddService(serviceName: serviceName))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddSource("MassTransit")
        .AddJaegerExporter(options =>
        {
            options.AgentHost = jaegerHost;
            options.AgentPort = jaegerPort;
            options.ExportProcessorType = ExportProcessorType.Batch;
        }));

// Registrazione dei servizi di dominio
builder.Services.AddScoped<IOrderService, OrderService>();

// Configurazione MassTransit con RabbitMQ
var rabbitMqConfig = builder.Configuration.GetSection("RabbitMQ");
var host = rabbitMqConfig["Host"] ?? "localhost";
var port = int.Parse(rabbitMqConfig["Port"] ?? "5672");
var virtualHost = rabbitMqConfig["VirtualHost"] ?? "/";
var username = rabbitMqConfig["Username"] ?? "guest";
var password = rabbitMqConfig["Password"] ?? "guest";

builder.Services.AddMassTransit(x =>
{
    // Registra tutti i consumers
    x.AddConsumer<CreateOrderCommandConsumer>();
    x.AddConsumer<ConfirmOrderCommandConsumer>();
    x.AddConsumer<ShipOrderCommandConsumer>();
    x.AddConsumer<DeliverOrderCommandConsumer>();
    x.AddConsumer<CancelOrderCommandConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(host, port, virtualHost, h =>
        {
            h.Username(username);
            h.Password(password);
        });

        // Configurazione degli endpoint per i consumers
        cfg.ReceiveEndpoint("order-create-queue", e =>
        {
            e.ConfigureConsumer<CreateOrderCommandConsumer>(context);
        });

        cfg.ReceiveEndpoint("order-confirm-queue", e =>
        {
            e.ConfigureConsumer<ConfirmOrderCommandConsumer>(context);
        });

        cfg.ReceiveEndpoint("order-ship-queue", e =>
        {
            e.ConfigureConsumer<ShipOrderCommandConsumer>(context);
        });

        cfg.ReceiveEndpoint("order-deliver-queue", e =>
        {
            e.ConfigureConsumer<DeliverOrderCommandConsumer>(context);
        });

        cfg.ReceiveEndpoint("order-cancel-queue", e =>
        {
            e.ConfigureConsumer<CancelOrderCommandConsumer>(context);
        });

        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();

var logger = host.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Ordering.Service starting...");
logger.LogInformation("Connected to RabbitMQ at {Host}:{Port}", host, port);
logger.LogInformation("Tracing configured for Jaeger at {JaegerHost}:{JaegerPort}", jaegerHost, jaegerPort);

await host.RunAsync();

