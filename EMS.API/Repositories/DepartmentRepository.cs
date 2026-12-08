using EMS.API.Data;
using EMS.API.Entities;
using EMS.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Department?> GetWithEmployeesAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }

        public async Task<bool> ExistsByNameAsync(
            string name,
            int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var normalized = name.Trim().ToLowerInvariant();

            return await DbSet
                .AnyAsync(d =>
                        d.Name.ToLower() == normalized &&
                        (!excludeId.HasValue || d.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task<bool> ExistsByCodeAsync(
            string code,
            int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(code))
                return false;

            var normalized = code.Trim().ToUpperInvariant();

            return await DbSet
                .AnyAsync(d =>
                        d.Code != null &&
                        d.Code.ToUpper() == normalized &&
                        (!excludeId.HasValue || d.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task<bool> HasActiveEmployeesAsync(
            int departmentId,
            CancellationToken cancellationToken = default)
        {
            return await Context.Employees
                .AnyAsync(e => e.DepartmentId == departmentId && e.IsActive, cancellationToken);
        }

        public async Task<(IReadOnlyList<(Department Department, int EmployeeCount)> Items, int TotalCount)> SearchAsync(
            string? search,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            var query = DbSet.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(d =>
                    EF.Functions.Like(d.Name, $"%{term}%") ||
                    (d.Code != null && EF.Functions.Like(d.Code, $"%{term}%")) ||
                    (d.Description != null && EF.Functions.Like(d.Description, $"%{term}%")));
            }

            if (isActive.HasValue)
                query = query.Where(d => d.IsActive == isActive.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(d => d.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new ValueTuple<Department, int>(
                    d,
                    d.Employees.Count(e => !e.IsDeleted)))
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }
}