using AutoMapper;
using EMS.API.Data;
using EMS.API.DTOs.Common;
using EMS.API.DTOs.Employee;
using EMS.API.Entities;
using EMS.API.Exceptions;
using EMS.API.Interfaces.Repositories;
using EMS.API.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IAuditService _auditService;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            IDepartmentRepository departmentRepository,
            IAuditService auditService,
            AppDbContext context,
            IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
            _auditService = auditService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResult<EmployeeDto>> GetAllAsync(
            EmployeeQueryParameters query,
            CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _employeeRepository.SearchAsync(
                query.Search,
                query.DepartmentId,
                query.IsActive,
                query.SortBy,
                query.SortDescending,
                query.PageNumber,
                query.PageSize,
                cancellationToken);

            return new PagedResult<EmployeeDto>(
                _mapper.Map<IReadOnlyList<EmployeeDto>>(items),
                totalCount,
                query.PageNumber,
                query.PageSize);
        }

        public async Task<EmployeeDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var employee = await _employeeRepository.GetWithDetailsAsync(id, cancellationToken)
                ?? throw new NotFoundException(nameof(Employee), id);

            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<EmployeeDto> CreateAsync(
            EmployeeCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (await _employeeRepository.ExistsByCodeAsync(dto.EmployeeCode, null, cancellationToken))
                throw new BadRequestException($"Employee code '{dto.EmployeeCode}' already exists.");

            if (await _employeeRepository.ExistsByEmailAsync(dto.Email, null, cancellationToken))
                throw new BadRequestException($"Email '{dto.Email}' already exists.");

            var department = await _departmentRepository.GetByIdAsync(dto.DepartmentId, cancellationToken)
                ?? throw new BadRequestException($"Department {dto.DepartmentId} does not exist.");

            var employee = _mapper.Map<Employee>(dto);
            employee.EmployeeCode = dto.EmployeeCode.Trim().ToUpperInvariant();
            employee.Email = dto.Email.Trim().ToLowerInvariant();

            await _employeeRepository.AddAsync(employee, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "CREATE", nameof(Employee), employee.Id.ToString(),
                $"Created employee {employee.EmployeeCode}", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            employee.Department = department;
            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<EmployeeDto> UpdateAsync(
            int id,
            EmployeeUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var employee = await _employeeRepository.GetWithDetailsAsync(id, cancellationToken)
                ?? throw new NotFoundException(nameof(Employee), id);

            if (await _employeeRepository.ExistsByEmailAsync(dto.Email, id, cancellationToken))
                throw new BadRequestException($"Email '{dto.Email}' is already used by another employee.");

            var department = await _departmentRepository.GetByIdAsync(dto.DepartmentId, cancellationToken)
                ?? throw new BadRequestException($"Department {dto.DepartmentId} does not exist.");

            _mapper.Map(dto, employee);
            employee.Email = dto.Email.Trim().ToLowerInvariant();

            _employeeRepository.Update(employee);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "UPDATE", nameof(Employee), employee.Id.ToString(),
                $"Updated employee {employee.EmployeeCode}", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            employee.Department = department;
            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException(nameof(Employee), id);

            _employeeRepository.SoftDelete(employee);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "DELETE", nameof(Employee), employee.Id.ToString(),
                $"Soft-deleted employee {employee.EmployeeCode}", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}