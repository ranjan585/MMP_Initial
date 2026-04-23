namespace MMP.API.Middleware
{
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message = "Forbidden")
            : base(message) { }
    }
}
