using EMS.API.DTOs.Department;
using FluentValidation;

namespace EMS.API.Validators
{
    public class DepartmentCreateValidator : AbstractValidator<DepartmentCreateDto>
    {
        public DepartmentCreateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Department name is required.")
                .MinimumLength(2).WithMessage("Department name must be at least 2 characters.")
                .MaximumLength(100).WithMessage("Department name must not exceed 100 characters.");

            RuleFor(x => x.Code)
                .MaximumLength(20).WithMessage("Department code must not exceed 20 characters.")
                .Matches("^[A-Za-z0-9_-]+$")
                    .WithMessage("Department code may only contain letters, digits, underscores, and hyphens.")
                .When(x => !string.IsNullOrWhiteSpace(x.Code));

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));
        }
    }
}