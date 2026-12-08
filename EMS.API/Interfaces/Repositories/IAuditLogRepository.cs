using EMS.API.Entities;

namespace EMS.API.Interfaces.Repositories
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog log, CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetByEntityAsync(
            string entityName,
            string? entityId,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetByUserAsync(
            string userId,
            DateTime? fromDate,
            DateTime? toDate,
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
