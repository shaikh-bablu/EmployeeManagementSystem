using EMS.API.DTOs.Attendance;
using EMS.API.Entities;
using FluentValidation;

namespace EMS.API.Validators
{
    public class AttendanceCreateValidator : AbstractValidator<AttendanceCreateDto>
    {
        public AttendanceCreateValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0).WithMessage("EmployeeId must be a positive number.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Date is required.")
                .LessThanOrEqualTo(DateTime.UtcNow.Date)
                    .WithMessage("Attendance date cannot be in the future.")
                .GreaterThan(DateTime.UtcNow.Date.AddYears(-5))
                    .WithMessage("Attendance date is too far in the past.");

            RuleFor(x => x.CheckInTime)
                .LessThanOrEqualTo(x => x.CheckOutTime!.Value)
                    .WithMessage("Check-in time must be before or equal to check-out time.")
                .When(x => x.CheckInTime.HasValue && x.CheckOutTime.HasValue);

            RuleFor(x => x.CheckOutTime)
                .GreaterThanOrEqualTo(x => x.CheckInTime!.Value)
                    .WithMessage("Check-out time must be after or equal to check-in time.")
                .When(x => x.CheckInTime.HasValue && x.CheckOutTime.HasValue);

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Attendance status is not valid.");

            RuleFor(x => x.Remarks)
                .MaximumLength(500).WithMessage("Remarks must not exceed 500 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Remarks));

            // A record with check-out must also have a check-in
            RuleFor(x => x.CheckInTime)
                .NotNull()
                    .WithMessage("Check-in time is required when check-out time is provided.")
                .When(x => x.CheckOutTime.HasValue);
        }
    }
}