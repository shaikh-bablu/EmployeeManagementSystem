namespace EMS.API.Exceptions
{
    public class AppException : Exception
    {
        public int StatusCode { get; }

        public string? ErrorCode { get; }

        public IDictionary<string, string[]>? Errors { get; }

        public AppException(string message, int statusCode = 500, string? errorCode = null)
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
        }

        public AppException(
            string message,
            int statusCode,
            string? errorCode,
            IDictionary<string, string[]>? errors)
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
            Errors = errors;
        }

        public AppException(
            string message,
            Exception innerException,
            int statusCode = 500,
            string? errorCode = null)
            : base(message, innerException)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
        }
    }
}