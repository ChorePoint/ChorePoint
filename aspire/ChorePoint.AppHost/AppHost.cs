using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

Log.Logger = new LoggerConfiguration().WriteTo.Console(theme: AnsiConsoleTheme.Code).CreateBootstrapLogger();

Log.Information("Starting ChorePoint.AppHost 〜(꒪꒳꒪)〜");

try
{
    var builder = DistributedApplication.CreateBuilder(args);

    var kidLoginCodeTimeout = builder.AddParameter("kid-login-code-timeout");
    var enableRequestHandlerPerformanceLogging = builder.AddParameter("enable-request-handler-performance-logging");

    var jwtKey = builder.AddParameter("jwt-key", secret: true);
    var jwtIssuer = builder.AddParameter("jwt-issuer");
    var jwtAudience = builder.AddParameter("jwt-audience");
    var jwtDuration = builder.AddParameter("jwt-duration");
    var jwtKidDuration = builder.AddParameter("jwt-kid-duration");
    var kidLoginCodeLength = builder.AddParameter("kid-login-code-length");

    var enableCaching = builder.AddParameter("enable-caching");

    var sensitiveDatabaseLogging = builder.AddParameter("database-log-sensitive-values");
    var enableMigrationService = builder.AddParameter("enable-migration-service");
    var seedTestData = builder.AddParameter("seed-test-data");

    var rabbitMqUsername = builder.AddParameter("rabbitmq-management-username", secret: true);
    var rabbitMqPassword = builder.AddParameter("rabbitmq-management-password", secret: true);
    var publisherQueryDelayInSeconds = builder.AddParameter("publisher-query-delay-in-seconds");
    var consumerDuplicateDetectionWindowInSeconds = builder.AddParameter("consumer-duplicate-detection-window-in-seconds");

    var globalMinimumLoggingLevel = builder.AddParameter("global-minimum-logging-level");
    var microsoftMinimumLoggingLevelOverride = builder.AddParameter("microsoft-minimum-logging-level-override");
    var aspNetCoreMinimumLoggingLevelOverride = builder.AddParameter("aspnetcore-minimum-logging-level-override");

    var enableSerilogRequestLoggingMiddleware = builder.AddParameter("enable-serilog-request-logging-middleware");
    var includeQueryInSerilogRequestLogs = builder.AddParameter("include-query-in-serilog-request-logs");

    var sensitiveDatabaseLoggingValue = bool.Parse(await sensitiveDatabaseLogging.Resource.GetValueAsync(CancellationToken.None)
                                              ?? throw new InvalidOperationException("'database-log-sensitive-values' must be set to either true or false"));
    var enableMigrationServiceValue = bool.Parse(await enableMigrationService.Resource.GetValueAsync(CancellationToken.None)
                                                 ?? throw new InvalidOperationException("'enable-migration-service' must be set to either true or false"));
    var seedTestDataValue = bool.Parse(await seedTestData.Resource.GetValueAsync(CancellationToken.None)
                                       ?? throw new InvalidOperationException("'seed-test-data' must be set to either true or false"));

    var postgres = builder.AddPostgres("postgres").WithDbGate();
    var redis = builder.AddRedis("redis").WithRedisCommander();
    var rabbitMq = builder.AddRabbitMQ("event-bus", rabbitMqUsername, rabbitMqPassword).WithManagementPlugin();
    if (!seedTestDataValue)
    {
        postgres.WithDataVolume();
        redis.WithDataVolume();
        rabbitMq.WithDataVolume();
    }
    else
    {
        if (!enableMigrationServiceValue)
        {
            throw new InvalidOperationException("Cannot enable test data seeding without also enabling ChorePoint.MigrationService");
        }
    }

    var connectionStringAdditions = string.Empty;
    if (sensitiveDatabaseLoggingValue)
    {
        connectionStringAdditions = "Include Error Detail=true;Log Parameters=true";
    }

    var db = postgres.AddDatabase("database");
    var dbConnection = builder
        .AddConnectionString("database-connection", ReferenceExpression.Create($"{db};{connectionStringAdditions}"))
        .WaitFor(db);

    var api = builder
        .AddDotnetProject("api", "../../ChorePoint.API/ChorePoint.API.csproj")
        .WithHttpHealthCheck("/health")
        .WithEnvironment("Api__KidLoginCodeTimeout", kidLoginCodeTimeout)
        .WithEnvironment("Api__EnableRequestHandlerPerformanceLogging", enableRequestHandlerPerformanceLogging)
        .WithEnvironment("Authentication__JwtKey", jwtKey)
        .WithEnvironment("Authentication__JwtIssuer", jwtIssuer)
        .WithEnvironment("Authentication__JwtAudience", jwtAudience)
        .WithEnvironment("Authentication__JwtDuration", jwtDuration)
        .WithEnvironment("Authentication__JwtKidDuration", jwtKidDuration)
        .WithEnvironment("Authentication__KidLoginCodeLength", kidLoginCodeLength)
        .WithEnvironment("Cache__EnableCaching", enableCaching)
        .WithEnvironment("Database__EnableSensitiveLogging", sensitiveDatabaseLogging)
        .WithEnvironment("EventBus__PublisherQueryDelayInSeconds", publisherQueryDelayInSeconds)
        .WithEnvironment("Logging__GlobalMinimumLevel", globalMinimumLoggingLevel)
        .WithEnvironment("Logging__MicrosoftMinimumLevelOverride", microsoftMinimumLoggingLevelOverride)
        .WithEnvironment("Logging__AspNetCoreMinimumLevelOverride", aspNetCoreMinimumLoggingLevelOverride)
        .WithEnvironment("SerilogRequestLogging__EnableSerilogRequestLoggingMiddleware", enableSerilogRequestLoggingMiddleware)
        .WithEnvironment("SerilogRequestLogging__IncludeQueryInRequestPath", includeQueryInSerilogRequestLogs)
        .WithReference(dbConnection)
        .WithReference(redis)
        .WithReference(rabbitMq)
        .WaitFor(redis)
        .WaitFor(rabbitMq);

    api.WithUrls(context =>
    {
        foreach (var url in context.Urls.Where(url => string.IsNullOrEmpty(url.DisplayText)).ToList())
        {
            if (url.Endpoint is null)
            {
                continue;
            }

            url.DisplayText = $"Scalar ({url.Endpoint.Scheme.ToUpperInvariant()})";

            if (url.DisplayLocation is UrlDisplayLocation.SummaryAndDetails)
            {
                context.Urls.Add(new ResourceUrlAnnotation
                {
                    Url = $"{url.Url[..url.Url.IndexOf("/scalar", StringComparison.Ordinal)]}/hangfire",
                    DisplayText = $"Hangfire ({url.Endpoint.Scheme.ToUpperInvariant()})"
                });
            }
        }
    });

    api.AddEFMigrations("ef-helper", "ChorePoint.Infrastructure.AppDbContext")
        .WithMigrationsProject("../../ChorePoint.Infrastructure/ChorePoint.Infrastructure.csproj");

    var completionStreakBreakerService = builder
        .AddDotnetProject("completion-streak-breaker-service", "../../services/ChorePoint.CompletionStreakBreakerService/ChorePoint.CompletionStreakBreakerService.csproj")
        .WithHttpHealthCheck("/health")
        .WithEnvironment("Database__EnableSensitiveLogging", sensitiveDatabaseLogging)
        .WithEnvironment("EventBus__ConsumerDuplicateDetectionWindowInSeconds", consumerDuplicateDetectionWindowInSeconds)
        .WithEnvironment("Logging__GlobalMinimumLevel", globalMinimumLoggingLevel)
        .WithEnvironment("Logging__MicrosoftMinimumLevelOverride", microsoftMinimumLoggingLevelOverride)
        .WithEnvironment("Logging__AspNetCoreMinimumLevelOverride", aspNetCoreMinimumLoggingLevelOverride)
        .WithEnvironment("SerilogRequestLogging__EnableSerilogRequestLoggingMiddleware", enableSerilogRequestLoggingMiddleware)
        .WithEnvironment("SerilogRequestLogging__IncludeQueryInRequestPath", includeQueryInSerilogRequestLogs)
        .WithReference(dbConnection)
        .WithReference(redis)
        .WithReference(rabbitMq)
        .WaitFor(redis)
        .WaitFor(rabbitMq);

    completionStreakBreakerService.WithUrl("/hangfire", "Hangfire");

    if (enableMigrationServiceValue)
    {
        var migrationService = builder
            .AddDotnetProject("migration-service", "../../services/ChorePoint.MigrationService/ChorePoint.MigrationService.csproj")
            .WithEnvironment("Database__EnableSensitiveLogging", sensitiveDatabaseLogging)
            .WithEnvironment("Database__SeedTestData", seedTestData)
            .WithEnvironment("Logging__GlobalMinimumLevel", globalMinimumLoggingLevel)
            .WithEnvironment("Logging__MicrosoftMinimumLevelOverride", microsoftMinimumLoggingLevelOverride)
            .WithEnvironment("Logging__AspNetCoreMinimumLevelOverride", aspNetCoreMinimumLoggingLevelOverride)
            .WithReference(dbConnection)
            .WaitFor(db);

        api.WithReference(migrationService);
        api.WaitForCompletion(migrationService);
        completionStreakBreakerService.WithReference(migrationService);
        completionStreakBreakerService.WaitForCompletion(migrationService);
    }
    else
    {
        api.WaitFor(db);
        completionStreakBreakerService.WaitFor(db);
    }

    builder
        .AddJavaScriptApp("website", "../../ChorePoint.Website")
        .WithHttpEndpoint(port: 4200, env: "PORT")
        .WithEnvironment("Authentication__KidLoginCodeLength", kidLoginCodeLength)
        .WithReference(api)
        .WaitFor(api);

    await builder.Build().RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "ChorePoint.AppHost startup terminated unexpectedly... ⎛⎝( ` ᢍ ´ )⎠⎞ᵐᵘʰᵃʰᵃ");
}
finally
{
    Log.Information("Bye bye... (ㄒoㄒ)");
    await Log.CloseAndFlushAsync();
}
