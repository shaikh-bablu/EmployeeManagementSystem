using EMS.API.Data;
using EMS.API.Entities;
using EMS.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Employee?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(e => e.Department)
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        }

        public async Task<bool> ExistsByCodeAsync(
            string employeeCode,
            int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(employeeCode))
                return false;

            var normalized = employeeCode.Trim().ToUpperInvariant();

            return await DbSet
                .AnyAsync(e =>
                        e.EmployeeCode.ToUpper() == normalized &&
                        (!excludeId.HasValue || e.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task<bool> ExistsByEmailAsync(
            string email,
            int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var normalized = email.Trim().ToLowerInvariant();

            return await DbSet
                .AnyAsync(e =>
                        e.Email.ToLower() == normalized &&
                        (!excludeId.HasValue || e.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task<(IReadOnlyList<Employee> Items, int TotalCount)> SearchAsync(
            string? search,
            int? departmentId,
            bool? isActive,
            string? sortBy,
            bool sortDescending,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            // Guard against invalid paging
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            var query = DbSet
                .AsNoTracking()
                .Include(e => e.Department)
                .AsQueryable();

            // ---------------- Filtering ----------------
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(e =>
                    EF.Functions.Like(e.FirstName, $"%{term}%") ||
                    EF.Functions.Like(e.LastName, $"%{term}%") ||
                    EF.Functions.Like(e.EmployeeCode, $"%{term}%") ||
                    EF.Functions.Like(e.Email, $"%{term}%") ||
                    (e.JobTitle != null && EF.Functions.Like(e.JobTitle, $"%{term}%")));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
                query = query.Where(e => e.DepartmentId == departmentId.Value);

            if (isActive.HasValue)
                query = query.Where(e => e.IsActive == isActive.Value);

            // ---------------- Total count (before paging) ----------------
            var totalCount = await query.CountAsync(cancellationToken);

            // ---------------- Sorting ----------------
            query = ApplySorting(query, sortBy, sortDescending);

            // ---------------- Pagination ----------------
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        private static IQueryable<Employee> ApplySorting(
            IQueryable<Employee> query,
            string? sortBy,
            bool sortDescending)
        {
            // Default sort: most recently hired first
            if (string.IsNullOrWhiteSpace(sortBy))
                return query.OrderByDescending(e => e.HireDate).ThenBy(e => e.Id);

            return sortBy.Trim().ToLowerInvariant() switch
            {
                "employeecode" => sortDescending
                    ? query.OrderByDescending(e => e.EmployeeCode)
                    : query.OrderBy(e => e.EmployeeCode),

                "firstname" => sortDescending
                    ? query.OrderByDescending(e => e.FirstName)
                    : query.OrderBy(e => e.FirstName),

                "lastname" => sortDescending
                    ? query.OrderByDescending(e => e.LastName)
                    : query.OrderBy(e => e.LastName),

                "email" => sortDescending
                    ? query.OrderByDescending(e => e.Email)
                    : query.OrderBy(e => e.Email),

                "jobtitle" => sortDescending
                    ? query.OrderByDescending(e => e.JobTitle)
                    : query.OrderBy(e => e.JobTitle),

                "hiredate" => sortDescending
                    ? query.OrderByDescending(e => e.HireDate)
                    : query.OrderBy(e => e.HireDate),

                "salary" => sortDescending
                    ? query.OrderByDescending(e => e.Salary)
                    : query.OrderBy(e => e.Salary),

                "department" => sortDescending
                    ? query.OrderByDescending(e => e.Department.Name)
                    : query.OrderBy(e => e.Department.Name),

                "isactive" => sortDescending
                    ? query.OrderByDescending(e => e.IsActive)
                    : query.OrderBy(e => e.IsActive),

                "createdat" => sortDescending
                    ? query.OrderByDescending(e => e.CreatedAt)
                    : query.OrderBy(e => e.CreatedAt),

                _ => query.OrderByDescending(e => e.HireDate).ThenBy(e => e.Id)
            };
        }
    }
}
