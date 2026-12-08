using EMS.API.Data;
using EMS.API.Entities;
using EMS.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Repositories
{
    public class AttendanceRepository : GenericRepository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Attendance?> GetWithEmployeeAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<bool> ExistsForEmployeeOnDateAsync(
            int employeeId,
            DateTime date,
            int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            var day = date.Date;

            return await DbSet
                .AnyAsync(a =>
                        a.EmployeeId == employeeId &&
                        a.Date.Date == day &&
                        (!excludeId.HasValue || a.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task<(IReadOnlyList<Attendance> Items, int TotalCount)> SearchAsync(
            int? employeeId,
            DateTime? fromDate,
            DateTime? toDate,
            AttendanceStatus? status,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            var query = DbSet
                .AsNoTracking()
                .Include(a => a.Employee)
                .AsQueryable();

            if (employeeId.HasValue && employeeId.Value > 0)
                query = query.Where(a => a.EmployeeId == employeeId.Value);

            if (fromDate.HasValue)
            {
                var from = fromDate.Value.Date;
                query = query.Where(a => a.Date >= from);
            }

            if (toDate.HasValue)
            {
                var to = toDate.Value.Date;
                query = query.Where(a => a.Date <= to);
            }

            if (status.HasValue)
                query = query.Where(a => a.Status == status.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(a => a.Date)
                .ThenBy(a => a.Employee.FirstName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<Dictionary<AttendanceStatus, int>> GetStatusSummaryAsync(
            DateTime fromDate,
            DateTime toDate,
            int? departmentId = null,
            CancellationToken cancellationToken = default)
        {
            var from = fromDate.Date;
            var to = toDate.Date;

            var query = DbSet
                .AsNoTracking()
                .Where(a => a.Date >= from && a.Date <= to);

            if (departmentId.HasValue && departmentId.Value > 0)
                query = query.Where(a => a.Employee.DepartmentId == departmentId.Value);

            var summary = await query
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            // Ensure all enum values are present (default = 0) so consumers don't need null checks
            var result = Enum.GetValues<AttendanceStatus>()
                .ToDictionary(s => s, _ => 0);

            foreach (var row in summary)
                result[row.Status] = row.Count;

            return result;
        }
    }
}