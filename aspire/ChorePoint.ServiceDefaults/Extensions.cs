using ChorePoint.ServiceDefaults.Options;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;

using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

using Serilog;
using Serilog.Events;

namespace ChorePoint.ServiceDefaults;

public static class Extensions
{
    private const string HealthChecksPolicyName = "HealthChecks";
    private const string HealthEndpointPath = "/health";
    private const string AlivenessEndpointPath = "/alive";

    extension(WebApplication app)
    {
        public WebApplication UseWebApplicationDefaults()
        {
            app.UseSerilogRequestLoggingIfEnabled();
            app.MapDefaultEndpoints();

            app.UseHttpsRedirection();

            return app;
        }

        private WebApplication MapDefaultEndpoints()
        {
            var healthChecks = app.MapGroup("");

            healthChecks
                .CacheOutput(HealthChecksPolicyName)
                .WithRequestTimeout(HealthChecksPolicyName);

            healthChecks.MapHealthChecks(HealthEndpointPath);

            healthChecks.MapHealthChecks(AlivenessEndpointPath, new HealthCheckOptions
            {
                Predicate = static r => r.Tags.Contains("live")
            });

            app.UseRequestTimeouts();
            app.UseOutputCache();

            return app;
        }

        private WebApplication UseSerilogRequestLoggingIfEnabled()
        {
            var serilogRequestLoggingOptions = app.Configuration.GetSection(SerilogRequestLoggingOptions.ConfigurationSectionName).Get<SerilogRequestLoggingOptions>()
                                 ?? throw new InvalidOperationException("SerilogRequestLogging options could not be populated correctly");

            if (serilogRequestLoggingOptions.EnableSerilogRequestLoggingMiddleware)
            {
                app.UseSerilogRequestLogging(configureOptions: options => options.IncludeQueryInRequestPath = serilogRequestLoggingOptions.IncludeQueryInRequestPath);
            }

            return app;
        }
    }

    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        public TBuilder AddServiceDefaults()
        {
            var loggingOptions = builder.Configuration.GetSection(LoggingOptions.ConfigurationSectionName).Get<LoggingOptions>()
                                 ?? throw new InvalidOperationException("Logging options could not be populated correctly");

            if (!Enum.TryParse(loggingOptions.GlobalMinimumLevel, out LogEventLevel globalMinimumLevel)
                || !Enum.TryParse(loggingOptions.MicrosoftMinimumLevelOverride, out LogEventLevel microsoftMinimumLevelOverride)
                || !Enum.TryParse(loggingOptions.AspNetCoreMinimumLevelOverride, out LogEventLevel aspNetCoreMinimumLevelOverride))
            {
                throw new InvalidOperationException("LoggingOptions values could not be converted to LogEventLevel");
            }

            var services = builder.Services;

            services.AddSerilog((serviceProvider, lc) => lc
                .ReadFrom.Configuration(builder.Configuration)
                .ReadFrom.Services(serviceProvider)
                .MinimumLevel.Is(globalMinimumLevel)
                .MinimumLevel.Override("Microsoft", microsoftMinimumLevelOverride)
                .MinimumLevel.Override("Microsoft.AspNetCore", aspNetCoreMinimumLevelOverride)
                .Enrich.FromLogContext()
                .WriteTo.OpenTelemetry()
            );
            builder.ConfigureOpenTelemetry();

            builder.AddDefaultHealthChecks();

            services.AddServiceDiscovery();

            services.ConfigureHttpClientDefaults(http =>
            {
                http.AddStandardResilienceHandler();
                http.AddServiceDiscovery();
            });

            services.Configure<LoggingOptions>(builder.Configuration.GetSection(LoggingOptions.ConfigurationSectionName));

            return builder;
        }

        private TBuilder ConfigureOpenTelemetry()
        {
            builder.Services
                .AddOpenTelemetry()
                .WithMetrics(metrics => metrics.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddRuntimeInstrumentation())
                .WithTracing(tracing => tracing
                    .AddSource(builder.Environment.ApplicationName)
                    .AddAspNetCoreInstrumentation(options =>
                        // Exclude health check requests from tracing
                        options.Filter = context =>
                            !context.Request.Path.StartsWithSegments(HealthEndpointPath)
                            && !context.Request.Path.StartsWithSegments(AlivenessEndpointPath)
                    )
                    .AddHttpClientInstrumentation());

            builder.AddOpenTelemetryExporters();

            return builder;
        }

        private TBuilder AddOpenTelemetryExporters()
        {
            var useOtlpExporter = !string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);

            if (useOtlpExporter)
            {
                builder.Services.AddOpenTelemetry().UseOtlpExporter();
            }

            return builder;
        }

        private TBuilder AddDefaultHealthChecks()
        {
            var services = builder.Services;

            services.AddRequestTimeouts(
                configure: static timeouts =>
                    timeouts.AddPolicy(HealthChecksPolicyName, TimeSpan.FromSeconds(5)));

            services.AddOutputCache(
                configureOptions: static caching =>
                    caching.AddPolicy(HealthChecksPolicyName,
                        build: static policy => policy.Expire(TimeSpan.FromSeconds(10))));

            services
                .AddHealthChecks()
                .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

            services.AddRequestTimeouts();
            services.AddOutputCache();

            return builder;
        }
    }
}
