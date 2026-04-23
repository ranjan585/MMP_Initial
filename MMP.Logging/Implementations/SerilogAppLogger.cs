using MMP.Logging.Abstractions;
using Serilog;

namespace MMP.Logging.Implementations;

public class SerilogAppLogger<T> : IAppLogger<T>
{
    private readonly ILogger _logger;

    public SerilogAppLogger()
    {
        _logger = Log.ForContext<T>();
    }

    public void LogInformation(string message, params object[] args)
        => _logger.Information(message, args);

    public void LogWarning(string message, params object[] args)
        => _logger.Warning(message, args);

    public void LogError(Exception ex, string message, params object[] args)
        => _logger.Error(ex, message, args);

    public void LogDebug(string message, params object[] args)
        => _logger.Debug(message, args);

    public void LogCritical(Exception ex, string message, params object[] args)
        => _logger.Fatal(ex, message, args);
}