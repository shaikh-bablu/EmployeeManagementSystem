using EMS.API.DTOs.Employee;
using FluentValidation;

namespace EMS.API.Validators
{
    public class EmployeeCreateValidator : AbstractValidator<EmployeeCreateDto>
    {
        public EmployeeCreateValidator()
        {
            RuleFor(x => x.EmployeeCode)
                .NotEmpty().WithMessage("Employee code is required.")
                .MaximumLength(20).WithMessage("Employee code must not exceed 20 characters.")
                .Matches("^[A-Za-z0-9_-]+$")
                    .WithMessage("Employee code may only contain letters, digits, underscores, and hyphens.");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(100).WithMessage("First name must not exceed 100 characters.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(100).WithMessage("Last name must not exceed 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .MaximumLength(256).WithMessage("Email must not exceed 256 characters.")
                .EmailAddress().WithMessage("Email is not in a valid format.");

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(20).WithMessage("Phone number must not exceed 20 characters.")
                .Matches(@"^\+?[0-9\s\-()]{7,20}$")
                    .WithMessage("Phone number is not in a valid format.")
                .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Date of birth is required.")
                .LessThan(DateTime.UtcNow.Date)
                    .WithMessage("Date of birth must be in the past.")
                .GreaterThan(DateTime.UtcNow.Date.AddYears(-120))
                    .WithMessage("Date of birth is not plausible.");

            RuleFor(x => x.HireDate)
                .NotEmpty().WithMessage("Hire date is required.")
                .GreaterThanOrEqualTo(x => x.DateOfBirth.AddYears(16))
                    .WithMessage("Hire date must be at least 16 years after date of birth.");

            RuleFor(x => x.JobTitle)
                .MaximumLength(100).WithMessage("Job title must not exceed 100 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.JobTitle));

            RuleFor(x => x.Salary)
                .GreaterThanOrEqualTo(0).WithMessage("Salary cannot be negative.")
                .LessThanOrEqualTo(10_000_000).WithMessage("Salary exceeds the maximum allowed value.")
                .When(x => x.Salary.HasValue);

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0).WithMessage("DepartmentId must be a positive number.");
        }
    }
}