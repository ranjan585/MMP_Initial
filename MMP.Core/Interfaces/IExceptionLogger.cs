// MMP.Core/Interfaces/IExceptionLogger.cs
namespace MMP.Core.Interfaces;

public interface IExceptionLogger
{
    Task LogAsync(Exception exception, string source, IDictionary<string, object?>? context = null);
}