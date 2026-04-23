using Microsoft.Extensions.Logging;
using MMP.Core.Exceptions;
using MMP.Core.Interfaces;

namespace MMP.Logging;

public class ExceptionLogger : IExceptionLogger
{
    private readonly ILogger<ExceptionLogger> _logger;

    public ExceptionLogger(ILogger<ExceptionLogger> logger)
    {
        _logger = logger;
    }

    public Task LogAsync(Exception exception, string source, IDictionary<string, object?>? context = null)
    {
        var logLevel = exception switch
        {
            NotFoundException => LogLevel.Warning,
            ValidationRuleException => LogLevel.Warning,
            MMPException => LogLevel.Error,
            _ => LogLevel.Critical
        };

        using (_logger.BeginScope(new Dictionary<string, object?>
        {
            ["Source"] = source,
            ["ErrorCode"] = (exception as MMPException)?.ErrorCode ?? "UNHANDLED",
            ["Context"] = context
        }))
        {
            _logger.Log(logLevel, exception,
                "[{Source}] {ErrorType}: {Message}",
                source, exception.GetType().Name, exception.Message);
        }

        return Task.CompletedTask;
    }
}