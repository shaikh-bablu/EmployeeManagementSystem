using EMS.API.Entities;
using EMS.API.Interfaces.Repositories;
using EMS.API.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace EMS.API.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuditService> _logger;

        public AuditService(
            IAuditLogRepository auditLogRepository,
            IHttpContextAccessor httpContextAccessor,
            ILogger<AuditService> logger)
        {
            _auditLogRepository = auditLogRepository;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task LogAsync(
            string action,
            string entityName,
            string? entityId = null,
            string? details = null,
            int? statusCode = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var http = _httpContextAccessor.HttpContext;
                var user = http?.User;

                var log = new AuditLog
                {
                    UserId = user?.FindFirstValue(ClaimTypes.NameIdentifier),
                    UserName = user?.FindFirstValue(ClaimTypes.Name),
                    Action = action,
                    EntityName = entityName,
                    EntityId = entityId,
                    Details = details,
                    IpAddress = http?.Connection.RemoteIpAddress?.ToString(),
                    HttpMethod = http?.Request.Method,
                    Path = http?.Request.Path.Value,
                    StatusCode = statusCode,
                    Timestamp = DateTime.UtcNow
                };

                await _auditLogRepository.AddAsync(log, cancellationToken);
            }
            catch (Exception ex)
            {
                // Audit failure must never break the business flow
                _logger.LogWarning(ex,
                    "Failed to write audit log for {Action} on {Entity}",
                    action, entityName);
            }
        }

        public Task LogCrudAsync(
            string action,
            string entityName,
            string? entityId,
            string? details = null,
            CancellationToken cancellationToken = default)
            => LogAsync(action, entityName, entityId, details, null, cancellationToken);

        public Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetByEntityAsync(
            string entityName,
            string? entityId,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
            => _auditLogRepository.GetByEntityAsync(entityName, entityId, pageNumber, pageSize, cancellationToken);

        public Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetByDateRangeAsync(
            DateTime fromDate,
            DateTime toDate,
            string? action,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
            => _auditLogRepository.GetByDateRangeAsync(fromDate, toDate, action, pageNumber, pageSize, cancellationToken);
    }
}