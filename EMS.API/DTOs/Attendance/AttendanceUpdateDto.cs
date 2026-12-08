using EMS.API.Entities;

namespace EMS.API.DTOs.Attendance
{
    public class AttendanceUpdateDto
    {
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
        public string? Remarks { get; set; }
    }
}