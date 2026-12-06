namespace EMS.API.Entities
{
    public class AuditLog
    {
        public long Id { get; set; }

        public string? UserId { get; set; }

        public string? UserName { get; set; }

        public string Action { get; set; } = string.Empty;

        public string EntityName { get; set; } = string.Empty;

        public string? EntityId { get; set; }

        public string? Details { get; set; }

        public string? IpAddress { get; set; }

        public string? HttpMethod { get; set; }

        public string? Path { get; set; }

        public int? StatusCode { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
