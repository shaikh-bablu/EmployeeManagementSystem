using AutoMapper;
using EMS.API.Data;
using EMS.API.DTOs.Attendance;
using EMS.API.DTOs.Common;
using EMS.API.Entities;
using EMS.API.Exceptions;
using EMS.API.Interfaces.Repositories;
using EMS.API.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IAuditService _auditService;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AttendanceService(
            IAttendanceRepository attendanceRepository,
            IEmployeeRepository employeeRepository,
            IAuditService auditService,
            AppDbContext context,
            IMapper mapper)
        {
            _attendanceRepository = attendanceRepository;
            _employeeRepository = employeeRepository;
            _auditService = auditService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResult<AttendanceDto>> GetAllAsync(
            AttendanceQueryParameters query,
            CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _attendanceRepository.SearchAsync(
                query.EmployeeId,
                query.FromDate,
                query.ToDate,
                query.Status,
                query.PageNumber,
                query.PageSize,
                cancellationToken);

            return new PagedResult<AttendanceDto>(
                _mapper.Map<IReadOnlyList<AttendanceDto>>(items),
                totalCount,
                query.PageNumber,
                query.PageSize);
        }

        public async Task<AttendanceDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var attendance = await _attendanceRepository.GetWithEmployeeAsync(id, cancellationToken)
                ?? throw new NotFoundException(nameof(Attendance), id);

            return _mapper.Map<AttendanceDto>(attendance);
        }

        public async Task<AttendanceDto> CreateAsync(
            AttendanceCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var employee = await _employeeRepository.GetByIdAsync(dto.EmployeeId, cancellationToken)
                ?? throw new BadRequestException($"Employee {dto.EmployeeId} does not exist.");

            if (await _attendanceRepository.ExistsForEmployeeOnDateAsync(
                    dto.EmployeeId, dto.Date, null, cancellationToken))
                throw new BadRequestException(
                    "An attendance record already exists for this employee on this date.");

            var attendance = _mapper.Map<Attendance>(dto);
            attendance.Date = dto.Date.Date;

            await _attendanceRepository.AddAsync(attendance, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "CREATE", nameof(Attendance), attendance.Id.ToString(),
                $"Attendance for {employee.EmployeeCode} on {attendance.Date:yyyy-MM-dd}",
                cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            attendance.Employee = employee;
            return _mapper.Map<AttendanceDto>(attendance);
        }

        public async Task<AttendanceDto> UpdateAsync(
            int id,
            AttendanceUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var attendance = await _attendanceRepository.GetWithEmployeeAsync(id, cancellationToken)
                ?? throw new NotFoundException(nameof(Attendance), id);

            if (dto.CheckInTime.HasValue && dto.CheckOutTime.HasValue &&
                dto.CheckOutTime.Value <= dto.CheckInTime.Value)
                throw new BadRequestException("Check-out time must be after check-in time.");

            _mapper.Map(dto, attendance);
            _attendanceRepository.Update(attendance);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "UPDATE", nameof(Attendance), attendance.Id.ToString(),
                $"Updated attendance for {attendance.Employee.EmployeeCode}", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<AttendanceDto>(attendance);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var attendance = await _attendanceRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException(nameof(Attendance), id);

            _attendanceRepository.SoftDelete(attendance);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "DELETE", nameof(Attendance), attendance.Id.ToString(),
                $"Soft-deleted attendance #{attendance.Id}", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<AttendanceDto> CheckInAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var employee = await _employeeRepository.GetByIdAsync(employeeId, cancellationToken)
                ?? throw new NotFoundException(nameof(Employee), employeeId);

            var today = DateTime.UtcNow.Date;

            if (await _attendanceRepository.ExistsForEmployeeOnDateAsync(
                    employeeId, today, null, cancellationToken))
                throw new BadRequestException("Already checked in today.");

            var now = DateTime.UtcNow;
            var attendance = new Attendance
            {
                EmployeeId = employeeId,
                Date = today,
                CheckInTime = now,
                Status = now.TimeOfDay > new TimeSpan(9, 15, 0)
                    ? AttendanceStatus.Late
                    : AttendanceStatus.Present
            };

            await _attendanceRepository.AddAsync(attendance, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "CHECK_IN", nameof(Attendance), attendance.Id.ToString(),
                $"Check-in for {employee.EmployeeCode}", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            attendance.Employee = employee;
            return _mapper.Map<AttendanceDto>(attendance);
        }

        public async Task<AttendanceDto> CheckOutAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var today = DateTime.UtcNow.Date;

            var attendance = await _attendanceRepository.Query(false)
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(
                    a => a.EmployeeId == employeeId && a.Date == today,
                    cancellationToken)
                ?? throw new NotFoundException("Attendance today for this employee", employeeId);

            if (attendance.CheckOutTime.HasValue)
                throw new BadRequestException("Already checked out today.");

            if (!attendance.CheckInTime.HasValue)
                throw new BadRequestException("Cannot check out without a check-in.");

            attendance.CheckOutTime = DateTime.UtcNow;

            if (attendance.CheckOutTime.Value <= attendance.CheckInTime.Value)
                throw new BadRequestException("Check-out time must be after check-in time.");

            _attendanceRepository.Update(attendance);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "CHECK_OUT", nameof(Attendance), attendance.Id.ToString(),
                $"Check-out for {attendance.Employee.EmployeeCode}", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<AttendanceDto>(attendance);
        }

        public Task<Dictionary<AttendanceStatus, int>> GetStatusSummaryAsync(
            DateTime fromDate,
            DateTime toDate,
            int? departmentId = null,
            CancellationToken cancellationToken = default)
            => _attendanceRepository.GetStatusSummaryAsync(fromDate, toDate, departmentId, cancellationToken);
    }
}