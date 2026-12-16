using ChorePoint.Application;
using ChorePoint.CompletionStreakResetService.Consumers;
using ChorePoint.CompletionStreakResetService.HangfireJobs;
using ChorePoint.Contracts.Constants;
using ChorePoint.Infrastructure.BuilderExtensions;
using ChorePoint.ServiceDefaults;

using Hangfire;

using MassTransit;

using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

Log.Logger = new LoggerConfiguration().WriteTo.Console(theme: AnsiConsoleTheme.Code).CreateBootstrapLogger();

Log.Information("Time to start resetting these streaks... ヽ(ﾟДﾟ)ﾉ");

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.AddServiceDefaults();

    builder.AddDatabase();
    builder.AddHangfire(HangfireConstants.CompletionStreakResetServiceHangfireQueueName);

    static void GetConsumers(IBusRegistrationConfigurator c) => c.AddConsumer<CompletionStreakIncreasedConsumer>();
    builder.AddEventBusConsumption(GetConsumers);

    var services = builder.Services;

    services.AddMediatR();
    services.AddDomainEventHandlers();

    services.AddTransient<ICompletionStreakResetJob, CompletionStreakResetJob>();

    var app = builder.Build();

    app.UseWebApplicationDefaults();

    app.UseHangfireDashboard();

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "ChorePoint.CompletionStreakResetService startup terminated unexpectedly, go check RabbitMQ... （╯°□°）╯︵( .o.)");
}
finally
{
    Log.Information("Don't come crying to me about those streaks! ┬──┬ ノ( ゜-゜ノ)");
    await Log.CloseAndFlushAsync();
}
