namespace EMS.API.DTOs.Employee
{
    public class EmployeeCreateDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime HireDate { get; set; }
        public string? JobTitle { get; set; }
        public decimal? Salary { get; set; }
        public bool IsActive { get; set; } = true;
        public int DepartmentId { get; set; }
    }
}