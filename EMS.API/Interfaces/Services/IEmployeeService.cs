using EMS.API.DTOs.Common;
using EMS.API.DTOs.Employee;

namespace EMS.API.Interfaces.Services
{
    public interface IEmployeeService
    {
        Task<PagedResult<EmployeeDto>> GetAllAsync(
            EmployeeQueryParameters query,
            CancellationToken cancellationToken = default);

        Task<EmployeeDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<EmployeeDto> CreateAsync(EmployeeCreateDto dto, CancellationToken cancellationToken = default);

        Task<EmployeeDto> UpdateAsync(int id, EmployeeUpdateDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}