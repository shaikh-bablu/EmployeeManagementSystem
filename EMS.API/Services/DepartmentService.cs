using AutoMapper;
using EMS.API.Data;
using EMS.API.DTOs.Common;
using EMS.API.DTOs.Department;
using EMS.API.Entities;
using EMS.API.Exceptions;
using EMS.API.Interfaces.Repositories;
using EMS.API.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IAuditService _auditService;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public DepartmentService(
            IDepartmentRepository departmentRepository,
            IAuditService auditService,
            AppDbContext context,
            IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _auditService = auditService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResult<DepartmentDto>> GetAllAsync(
            string? search,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _departmentRepository.SearchAsync(
                search, isActive, pageNumber, pageSize, cancellationToken);

            var dtos = items
                .Select(t => {
                    var dto = _mapper.Map<DepartmentDto>(t.Department);
                    dto.EmployeeCount = t.EmployeeCount;
                    return dto;
                })
                .ToList();

            return new PagedResult<DepartmentDto>(dtos, totalCount, pageNumber, pageSize);
        }

        public async Task<DepartmentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var department = await _departmentRepository.GetWithEmployeesAsync(id, cancellationToken)
                ?? throw new NotFoundException(nameof(Department), id);

            var dto = _mapper.Map<DepartmentDto>(department);
            dto.EmployeeCount = department.Employees.Count(e => !e.IsDeleted);
            return dto;
        }

        public async Task<DepartmentDto> CreateAsync(
            DepartmentCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (await _departmentRepository.ExistsByNameAsync(dto.Name, null, cancellationToken))
                throw new BadRequestException($"Department name '{dto.Name}' already exists.");

            if (!string.IsNullOrWhiteSpace(dto.Code) &&
                await _departmentRepository.ExistsByCodeAsync(dto.Code, null, cancellationToken))
                throw new BadRequestException($"Department code '{dto.Code}' already exists.");

            var department = _mapper.Map<Department>(dto);
            department.Name = dto.Name.Trim();
            department.Code = string.IsNullOrWhiteSpace(dto.Code) ? null : dto.Code.Trim().ToUpperInvariant();

            await _departmentRepository.AddAsync(department, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "CREATE", nameof(Department), department.Id.ToString(),
                $"Created department '{department.Name}'", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var result = _mapper.Map<DepartmentDto>(department);
            result.EmployeeCount = 0;
            return result;
        }

        public async Task<DepartmentDto> UpdateAsync(
            int id,
            DepartmentUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var department = await _departmentRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException(nameof(Department), id);

            if (await _departmentRepository.ExistsByNameAsync(dto.Name, id, cancellationToken))
                throw new BadRequestException($"Department name '{dto.Name}' is already used.");

            if (!string.IsNullOrWhiteSpace(dto.Code) &&
                await _departmentRepository.ExistsByCodeAsync(dto.Code, id, cancellationToken))
                throw new BadRequestException($"Department code '{dto.Code}' is already used.");

            _mapper.Map(dto, department);
            department.Name = dto.Name.Trim();
            department.Code = string.IsNullOrWhiteSpace(dto.Code) ? null : dto.Code.Trim().ToUpperInvariant();

            _departmentRepository.Update(department);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "UPDATE", nameof(Department), department.Id.ToString(),
                $"Updated department '{department.Name}'", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var result = _mapper.Map<DepartmentDto>(department);
            result.EmployeeCount = await _context.Employees
                .CountAsync(e => e.DepartmentId == id && !e.IsDeleted, cancellationToken);
            return result;
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var department = await _departmentRepository.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException(nameof(Department), id);

            if (await _departmentRepository.HasActiveEmployeesAsync(id, cancellationToken))
                throw new BadRequestException(
                    "Cannot delete a department that still has active employees.");

            _departmentRepository.SoftDelete(department);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "DELETE", nameof(Department), department.Id.ToString(),
                $"Soft-deleted department '{department.Name}'", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}