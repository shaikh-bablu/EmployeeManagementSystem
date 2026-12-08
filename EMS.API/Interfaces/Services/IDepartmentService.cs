using EMS.API.DTOs.Common;
using EMS.API.DTOs.Department;

namespace EMS.API.Interfaces.Services
{
    public interface IDepartmentService
    {
        Task<PagedResult<DepartmentDto>> GetAllAsync(
            string? search,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<DepartmentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<DepartmentDto> CreateAsync(DepartmentCreateDto dto, CancellationToken cancellationToken = default);

        Task<DepartmentDto> UpdateAsync(int id, DepartmentUpdateDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}