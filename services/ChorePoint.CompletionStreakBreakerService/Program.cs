using ChorePoint.Application;
using ChorePoint.CompletionStreakBreakerService.Consumers;
using ChorePoint.Infrastructure.BuilderExtensions;
using ChorePoint.ServiceDefaults;

using Hangfire;

using MassTransit;

using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

Log.Logger = new LoggerConfiguration().WriteTo.Console(theme: AnsiConsoleTheme.Code).CreateBootstrapLogger();

Log.Information("Time to start breaking these streaks... ヽ(ﾟДﾟ)ﾉ");

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.AddServiceDefaults();

    builder.AddDatabase();
    builder.AddHangfire();

    static void GetConsumers(IBusRegistrationConfigurator c) => c.AddConsumer<CompletionStreakIncreasedConsumer>();
    builder.AddEventBusConsumption(GetConsumers);

    var services = builder.Services;

    services.AddMediatR();
    services.AddDomainEventHandlers();

    var app = builder.Build();

    app.UseSerilogRequestLoggingIfEnabled();

    app.MapDefaultEndpoints();
    app.UseHttpsRedirection();
    app.UseHangfireDashboard();

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "ChorePoint.CompletionStreakBreakerService startup terminated unexpectedly, go check RabbitMQ... （╯°□°）╯︵( .o.)");
}
finally
{
    Log.Information("Don't come crying to me about those streaks! ┬──┬ ノ( ゜-゜ノ)");
    await Log.CloseAndFlushAsync();
}
