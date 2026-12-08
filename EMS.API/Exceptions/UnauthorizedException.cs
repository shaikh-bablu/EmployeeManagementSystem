namespace EMS.API.Exceptions
{
    public class UnauthorizedException : AppException
    {
        public const int DefaultStatusCode = StatusCodes.Status401Unauthorized;

        public UnauthorizedException()
            : base("Authentication is required.", DefaultStatusCode, "UNAUTHORIZED")
        {
        }

        public UnauthorizedException(string message)
            : base(message, DefaultStatusCode, "UNAUTHORIZED")
        {
        }

        public UnauthorizedException(string message, string errorCode)
            : base(message, DefaultStatusCode, errorCode)
        {
        }
    }
}