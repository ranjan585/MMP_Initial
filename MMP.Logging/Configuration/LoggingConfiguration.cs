using Serilog;
using Serilog.Events;

namespace MMP.Logging.Configuration;

public static class LoggingConfiguration
{
    /// <summary>
    /// Call once at app startup (Program.cs / host builder).
    /// Writes rolling daily log files to /logs/mmp-.log
    /// </summary>
    public static void ConfigureSerilog(
        string logDirectory = "logs",
        LogEventLevel minimumLevel = LogEventLevel.Information)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Is(minimumLevel)
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName() 
            .Enrich.WithThreadId() 
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                path: Path.Combine(logDirectory, "mmp-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{SourceContext}] " +
                                "[Machine:{MachineName}] [Thread:{ThreadId}] {Message:lj}{NewLine}{Exception}",
                fileSizeLimitBytes: 50 * 1024 * 1024,   // 50 MB cap per file
                rollOnFileSizeLimit: true,
                shared: false)
            .CreateLogger();
    }
}