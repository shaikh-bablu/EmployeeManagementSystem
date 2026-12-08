using EMS.API.Entities;

namespace EMS.API.DTOs.Attendance
{
    public class AttendanceQueryParameters
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 20;
        private int _pageNumber = 1;

        public int? EmployeeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public AttendanceStatus? Status { get; set; }

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? 1 : value;
        }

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