using EMS.API.Entities;

namespace EMS.API.Interfaces.Repositories
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        Task<Department?> GetWithEmployeesAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByNameAsync(
            string name,
            int? excludeId = null,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByCodeAsync(
            string code,
            int? excludeId = null,
            CancellationToken cancellationToken = default);

        Task<bool> HasActiveEmployeesAsync(int departmentId, CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<(Department Department, int EmployeeCount)> Items, int TotalCount)> SearchAsync(
            string? search,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
