using EMS.API.Entities;

namespace EMS.API.Interfaces.Repositories
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<Employee?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByCodeAsync(
            string employeeCode,
            int? excludeId = null,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByEmailAsync(
            string email,
            int? excludeId = null,
            CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<Employee> Items, int TotalCount)> SearchAsync(
            string? search,
            int? departmentId,
            bool? isActive,
            string? sortBy,
            bool sortDescending,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
