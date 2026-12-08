namespace EMS.API.Exceptions
{
    public class NotFoundException : AppException
    {
        public const int DefaultStatusCode = StatusCodes.Status404NotFound;

        public string? EntityName { get; }

        public object? EntityKey { get; }

        public NotFoundException(string message)
            : base(message, DefaultStatusCode, "NOT_FOUND")
        {
        }

        public NotFoundException(string entityName, object entityKey)
            : base($"{entityName} with id '{entityKey}' was not found.",
                   DefaultStatusCode,
                   "NOT_FOUND")
        {
            EntityName = entityName;
            EntityKey = entityKey;
        }

        public NotFoundException(string entityName, object entityKey, string message)
            : base(message, DefaultStatusCode, "NOT_FOUND")
        {
            EntityName = entityName;
            EntityKey = entityKey;
        }
    }
}