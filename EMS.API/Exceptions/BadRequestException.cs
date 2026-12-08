namespace EMS.API.Exceptions
{
    public class BadRequestException : AppException
    {
        public const int DefaultStatusCode = StatusCodes.Status400BadRequest;

        public BadRequestException(string message)
            : base(message, DefaultStatusCode, "BAD_REQUEST")
        {
        }

        public BadRequestException(IDictionary<string, string[]> errors)
            : base("One or more validation errors occurred.",
                   DefaultStatusCode,
                   "VALIDATION_FAILED",
                   errors)
        {
        }

        public BadRequestException(string message, IDictionary<string, string[]> errors)
            : base(message, DefaultStatusCode, "VALIDATION_FAILED", errors)
        {
        }

        public BadRequestException(string message, string errorCode)
            : base(message, DefaultStatusCode, errorCode)
        {
        }
    }
}