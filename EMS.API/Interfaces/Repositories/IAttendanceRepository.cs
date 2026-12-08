using EMS.API.Entities;

namespace EMS.API.Interfaces.Repositories
{
    public interface IAttendanceRepository : IGenericRepository<Attendance>
    {
        Task<Attendance?> GetWithEmployeeAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsForEmployeeOnDateAsync(
            int employeeId,
            DateTime date,
            int? excludeId = null,
            CancellationToken cancellationToken = default);

        Task<(IReadOnlyList<Attendance> Items, int TotalCount)> SearchAsync(
            int? employeeId,
            DateTime? fromDate,
            DateTime? toDate,
            AttendanceStatus? status,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<Dictionary<AttendanceStatus, int>> GetStatusSummaryAsync(
            DateTime fromDate,
            DateTime toDate,
            int? departmentId = null,
            CancellationToken cancellationToken = default);
    }
}
