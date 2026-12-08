using EMS.API.Entities;

namespace EMS.API.Interfaces.Services
{
    public interface IAuditService
    {
        Task LogAsync(
            string action,
            string entityName,
            string? entityId = null,
            string? details = null,
            int? statusCode = null,
            CancellationToken cancellationToken = default);

        Task LogCrudAsync(
            string action,
            string entityName,
            string? entityId,
            string? details = null,
            CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetByEntityAsync(
            string entityName,
            string? entityId,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetByDateRangeAsync(
            DateTime fromDate,
            DateTime toDate,
            string? action,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}