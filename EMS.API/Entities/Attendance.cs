namespace EMS.API.Entities
{
    public class Attendance : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public DateTime Date { get; set; }

        public DateTime? CheckInTime { get; set; }

        public DateTime? CheckOutTime { get; set; }

        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;

        public string? Remarks { get; set; }

        public TimeSpan? WorkDuration =>
            CheckInTime.HasValue && CheckOutTime.HasValue
                ? CheckOutTime.Value - CheckInTime.Value
                : null;
    }

    public enum AttendanceStatus
    {
        Present = 0,
        Absent = 1,
        Late = 2,
        HalfDay = 3,
        Leave = 4,
        Holiday = 5
    }
}
