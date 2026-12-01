using System.Diagnostics;

using MediatR;

using Microsoft.Extensions.Logging;

namespace ChorePoint.Application.Behaviours;

// ReSharper disable once ContextualLoggerProblem
public partial class RequestHandlerPerformanceLoggingBehavior<TRequest, TResponse>(ILogger<TRequest> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = request.GetType().Name;
        var correlationGuid = Guid.NewGuid().ToString();

        var requestNameWithGuid = $"{requestName}-{correlationGuid}";

        LogStart(requestNameWithGuid);

        try
        {
            LogRequestDebug(requestNameWithGuid, request);
        }
        catch (NotSupportedException)
        {
            LogRequestNameWithGuidCouldNotSerializeTheRequest(requestNameWithGuid);
        }

        TResponse response;
        var stopwatch = Stopwatch.StartNew();
        try
        {
            response = await next(cancellationToken);
        }
        finally
        {
            stopwatch.Stop();
            LogEnd(requestNameWithGuid, stopwatch.ElapsedMilliseconds);
        }

        return response;
    }

    [LoggerMessage(LogLevel.Information, "[HANDLER_START] {RequestNameWithGuid}")]
    partial void LogStart(string requestNameWithGuid);

    [LoggerMessage(LogLevel.Debug, "[HANDLER_REQUEST_DEBUG] {RequestNameWithGuid} {Request}")]
    partial void LogRequestDebug(string requestNameWithGuid, object request);

    [LoggerMessage(LogLevel.Error, "{RequestNameWithGuid} Could not serialize the request for debug request logging")]
    partial void LogRequestNameWithGuidCouldNotSerializeTheRequest(string requestNameWithGuid);

    [LoggerMessage(LogLevel.Information, "[HANDLER_END] {RequestNameWithGuid} [{StopwatchElapsedMilliseconds}ms]")]
    partial void LogEnd(string requestNameWithGuid, long stopwatchElapsedMilliseconds);
}
