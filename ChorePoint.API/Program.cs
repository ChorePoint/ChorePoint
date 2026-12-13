using ChorePoint.Application;
using ChorePoint.Contracts.Constants;
using ChorePoint.Infrastructure.BuilderExtensions;
using ChorePoint.Infrastructure.Middleware;
using ChorePoint.Infrastructure.Middleware.ExceptionHandling;
using ChorePoint.Infrastructure.OpenAPI;
using ChorePoint.ServiceDefaults;

using Hangfire;

using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

Log.Logger = new LoggerConfiguration().WriteTo.Console(theme: AnsiConsoleTheme.Code).CreateBootstrapLogger();

Log.Information("Starting ChorePoint.API ≧◡≦");

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.AddServiceDefaults();

    builder.AddAuthentication();
    builder.AddDatabase();
    builder.AddEventBusPublishing();
    builder.AddCaching();
    builder.AddHangfire(HangfireConstants.ApiHangfireQueueName);
    builder.AddApplication();

    var services = builder.Services;

    services.AddMediatR();
    services.AddRequestHandlers();
    services.AddDomainEventHandlers();

    services.AddControllers();
    services.AddHttpContextAccessor();

    services.AddScalar();
    services.AddExceptionHandler();
    services.AddGlobalRateLimiter();

    var app = builder.Build();

    app.UseWebApplicationDefaults();

    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.UseScalar();
    app.UseExceptionHandler();
    app.UseRateLimiter();
    app.UseHangfireDashboard();

    await app.RunAsync();
}
// See https://github.com/dotnet/efcore/issues/29923
catch (Exception ex) when (ex is not HostAbortedException && ex.Source is not "Microsoft.EntityFrameworkCore.Design")
{
    Log.Fatal(ex, "ChorePoint.API startup terminated unexpectedly! (╯'□')╯︵ ┻━┻");
}
finally
{
    Log.Information("API out! ᕦ(ò_óˇ)ᕤ");
    await Log.CloseAndFlushAsync();
}
