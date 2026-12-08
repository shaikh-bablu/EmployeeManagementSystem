namespace EMS.API.DTOs.Department
{
    public class DepartmentCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}