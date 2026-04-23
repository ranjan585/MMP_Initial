namespace MMP.Core.Exceptions;

public class MMPException : Exception
{
    public string ErrorCode { get; }
    public object? Context { get; }

    public MMPException(string message, string errorCode = "INTERNAL_ERROR", object? context = null)
        : base(message)
    {
        ErrorCode = errorCode;
        Context = context;
    }

    public MMPException(string message, Exception inner, string errorCode = "INTERNAL_ERROR")
        : base(message, inner)
    {
        ErrorCode = errorCode;
    }
}

public class ValidationRuleException : MMPException
{
    public IEnumerable<string> Errors { get; }

    public ValidationRuleException(IEnumerable<string> errors)
        : base("Validation failed", "VALIDATION_FAILED")
    {
        Errors = errors;
    }
}

public class NotFoundException : MMPException
{
    public NotFoundException(string resource, object key)
        : base($"{resource} with key '{key}' was not found.", "NOT_FOUND") { }
}