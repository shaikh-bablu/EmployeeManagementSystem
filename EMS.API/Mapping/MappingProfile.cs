using AutoMapper;
using EMS.API.DTOs.Attendance;
using EMS.API.DTOs.Department;
using EMS.API.DTOs.Employee;
using EMS.API.Entities;

namespace EMS.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // -----------------------------------------------------------
            // Employee
            // -----------------------------------------------------------
            CreateMap<Employee, EmployeeDto>()
                .ForMember(d => d.FullName,
                    o => o.MapFrom(s => $"{s.FirstName} {s.LastName}".Trim()))
                .ForMember(d => d.DepartmentName,
                    o => o.MapFrom(s => s.Department != null ? s.Department.Name : string.Empty));

            CreateMap<EmployeeCreateDto, Employee>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.Attendances, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore());

            // Updates: ignore non-updatable fields
            CreateMap<EmployeeUpdateDto, Employee>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.EmployeeCode, o => o.Ignore())
                .ForMember(d => d.Department, o => o.Ignore())
                .ForMember(d => d.Attendances, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore());

            // -----------------------------------------------------------
            // Department
            // -----------------------------------------------------------
            CreateMap<Department, DepartmentDto>()
                .ForMember(d => d.EmployeeCount,
                    o => o.MapFrom(s => s.Employees.Count(e => !e.IsDeleted)));

            CreateMap<DepartmentCreateDto, Department>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Employees, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore());

            CreateMap<DepartmentUpdateDto, Department>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Employees, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore());

            // -----------------------------------------------------------
            // Attendance
            // -----------------------------------------------------------
            CreateMap<Attendance, AttendanceDto>()
                .ForMember(d => d.EmployeeCode,
                    o => o.MapFrom(s => s.Employee != null ? s.Employee.EmployeeCode : string.Empty))
                .ForMember(d => d.EmployeeName,
                    o => o.MapFrom(s => s.Employee != null
                        ? $"{s.Employee.FirstName} {s.Employee.LastName}".Trim()
                        : string.Empty))
                .ForMember(d => d.WorkDuration,
                    o => o.MapFrom(s => s.WorkDuration))
                .ForMember(d => d.StatusName,
                    o => o.MapFrom(s => s.Status.ToString()));

            CreateMap<AttendanceCreateDto, Attendance>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Employee, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore());

            CreateMap<AttendanceUpdateDto, Attendance>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.EmployeeId, o => o.Ignore())
                .ForMember(d => d.Date, o => o.Ignore())
                .ForMember(d => d.Employee, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore());
        }
    }
}