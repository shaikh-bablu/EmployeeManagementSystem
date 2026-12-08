using EMS.API.DTOs.Auth;
using FluentValidation;

namespace EMS.API.Validators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.UserNameOrEmail)
                .NotEmpty().WithMessage("Username or email is required.")
                .MaximumLength(256).WithMessage("Username or email must not exceed 256 characters.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MaximumLength(128).WithMessage("Password must not exceed 128 characters.");
        }
    }
}