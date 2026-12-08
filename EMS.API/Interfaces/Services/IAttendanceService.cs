using EMS.API.DTOs.Attendance;
using EMS.API.DTOs.Common;
using EMS.API.Entities;

namespace EMS.API.Interfaces.Services
{
    public interface IAttendanceService
    {
        Task<PagedResult<AttendanceDto>> GetAllAsync(
            AttendanceQueryParameters query,
            CancellationToken cancellationToken = default);

        Task<AttendanceDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<AttendanceDto> CreateAsync(AttendanceCreateDto dto, CancellationToken cancellationToken = default);

        Task<AttendanceDto> UpdateAsync(int id, AttendanceUpdateDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>Records a check-in for the given employee at the current UTC time.</summary>
        Task<AttendanceDto> CheckInAsync(int employeeId, CancellationToken cancellationToken = default);

        /// <summary>Records a check-out for the given employee at the current UTC time.</summary>
        Task<AttendanceDto> CheckOutAsync(int employeeId, CancellationToken cancellationToken = default);

        /// <summary>Aggregated counts by status for reporting dashboards.</summary>
        Task<Dictionary<AttendanceStatus, int>> GetStatusSummaryAsync(
            DateTime fromDate,
            DateTime toDate,
            int? departmentId = null,
            CancellationToken cancellationToken = default);
    }
}