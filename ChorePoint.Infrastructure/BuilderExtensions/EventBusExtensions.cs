using ChorePoint.Infrastructure.Options;

using MassTransit;
using MassTransit.Logging;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ChorePoint.Infrastructure.BuilderExtensions;

public static class EventBusExtensions
{
    extension(IHostApplicationBuilder builder)
    {
        public IHostApplicationBuilder AddEventBusPublishing()
        {
            var eventBusOptions = GetAndRegisterEventBusOptions(builder);

            builder.Services.AddMassTransit(brc =>
            {
                brc.AddEntityFrameworkOutbox<AppDbContext>(cfg =>
                {
                    cfg.QueryDelay = TimeSpan.FromSeconds(eventBusOptions.PublisherQueryDelayInSeconds);

                    cfg.UsePostgres();
                    cfg.UseBusOutbox();
                });

                brc.UsingRabbitMq((_, cfg) =>
                {
                    cfg.Host(new Uri(GetEventBusConnectionString(builder.Configuration)));
                    cfg.AutoStart = true;
                });
            });
            RegisterMassTransitOpenTelemetry(builder.Services);

            return builder;
        }

        public IHostApplicationBuilder AddEventBusConsumption(Action<IBusRegistrationConfigurator> consumers)
        {
            var eventBusOptions = GetAndRegisterEventBusOptions(builder);

            Action<IBusRegistrationConfigurator> massTransitConfigurator = brc =>
            {
                brc.AddEntityFrameworkOutbox<AppDbContext>(cfg =>
                {
                    cfg.DuplicateDetectionWindow = TimeSpan.FromSeconds(eventBusOptions.ConsumerDuplicateDetectionWindowInSeconds);

                    cfg.UsePostgres();
                });

                brc.SetDefaultEndpointNameFormatter();

                brc.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(new Uri(GetEventBusConnectionString(builder.Configuration)));
                    cfg.ConfigureEndpoints(context);
                });
            };
            massTransitConfigurator += consumers;

            builder.Services.AddMassTransit(massTransitConfigurator);
            RegisterMassTransitOpenTelemetry(builder.Services);

            return builder;
        }
    }

    private static EventBusOptions GetAndRegisterEventBusOptions(IHostApplicationBuilder builder)
    {
        builder.Services.Configure<EventBusOptions>(builder.Configuration.GetSection(EventBusOptions.ConfigurationSectionName));

        return builder.Configuration.GetSection(EventBusOptions.ConfigurationSectionName).Get<EventBusOptions>()
                              ?? throw new InvalidOperationException("EventBus options could not be populated correctly");
    }

    private static string GetEventBusConnectionString(IConfigurationManager configuration)
    {
        return configuration.GetConnectionString("event-bus")
            ?? throw new InvalidOperationException("RabbitMQ connection string does not exist");
    }

    private static void RegisterMassTransitOpenTelemetry(IServiceCollection services)
    {
        services.AddOpenTelemetry()
            .WithMetrics(mpb => mpb.AddMeter(DiagnosticHeaders.DefaultListenerName))
            .WithTracing(tpb => tpb.AddSource(DiagnosticHeaders.DefaultListenerName));
    }
}
