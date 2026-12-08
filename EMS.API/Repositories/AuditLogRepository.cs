using EMS.API.Data;
using EMS.API.Entities;
using EMS.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Repositories
{
    /// <summary>
    /// Append-only repository for audit log records. Does NOT derive from
    /// GenericRepository because <see cref="AuditLog"/> is not a BaseEntity
    /// and must never be updated or deleted through the API.
    /// </summary>
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AppDbContext _context;

        public AuditLogRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAsync(AuditLog log, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(log);

            if (log.Timestamp == default)
                log.Timestamp = DateTime.UtcNow;

            await _context.AuditLogs.AddAsync(log, cancellationToken);
        }

        public async Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetByEntityAsync(
            string entityName,
            string? entityId,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(entityName))
                return (Array.Empty<AuditLog>(), 0);

            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            var query = _context.AuditLogs
                .AsNoTracking()
                .Where(a => a.EntityName == entityName);

            if (!string.IsNullOrWhiteSpace(entityId))
                query = query.Where(a => a.EntityId == entityId);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(a => a.Timestamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetByUserAsync(
            string userId,
            DateTime? fromDate,
            DateTime? toDate,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (Array.Empty<AuditLog>(), 0);

            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            var query = _context.AuditLogs
                .AsNoTracking()
                .Where(a => a.UserId == userId);

            if (fromDate.HasValue)
                query = query.Where(a => a.Timestamp >= fromDate.Value.Date);

            if (toDate.HasValue)
            {
                var toExclusive = toDate.Value.Date.AddDays(1);
                query = query.Where(a => a.Timestamp < toExclusive);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(a => a.Timestamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetByDateRangeAsync(
            DateTime fromDate,
            DateTime toDate,
            string? action,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            var from = fromDate.Date;
            var toExclusive = toDate.Date.AddDays(1);

            var query = _context.AuditLogs
                .AsNoTracking()
                .Where(a => a.Timestamp >= from && a.Timestamp < toExclusive);

            if (!string.IsNullOrWhiteSpace(action))
                query = query.Where(a => a.Action == action);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(a => a.Timestamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }
}