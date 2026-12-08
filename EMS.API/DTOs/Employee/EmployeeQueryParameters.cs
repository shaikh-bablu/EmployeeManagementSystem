namespace EMS.API.DTOs.Employee
{
    public class EmployeeQueryParameters
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 20;

        public string? Search { get; set; }
        public int? DepartmentId { get; set; }
        public bool? IsActive { get; set; }

        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = true;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? 1 : value;
        }
        private int _pageNumber = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value switch
            {
                < 1 => 20,
                > MaxPageSize => MaxPageSize,
                _ => value
            };
        }
    }
}