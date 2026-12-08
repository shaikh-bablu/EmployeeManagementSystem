using EMS.API.Data;
using EMS.API.DTOs.Auth;
using EMS.API.Entities;
using EMS.API.Exceptions;
using EMS.API.Interfaces.Repositories;
using EMS.API.Interfaces.Services;
using EMS.API.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EMS.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ITokenService _tokenService;
        private readonly IAuditService _auditService;
        private readonly AppDbContext _context;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepository,
            IEmployeeRepository employeeRepository,
            ITokenService tokenService,
            IAuditService auditService,
            AppDbContext context,
            ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _employeeRepository = employeeRepository;
            _tokenService = tokenService;
            _auditService = auditService;
            _context = context;
            _logger = logger;
        }

        public async Task<AuthResponseDto> RegisterAsync(
            RegisterRequestDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (await _userRepository.ExistsByUserNameAsync(dto.UserName, null, cancellationToken))
                throw new BadRequestException($"Username '{dto.UserName}' is already taken.");

            if (await _userRepository.ExistsByEmailAsync(dto.Email, null, cancellationToken))
                throw new BadRequestException($"Email '{dto.Email}' is already registered.");

            if (dto.EmployeeId.HasValue)
            {
                var employee = await _employeeRepository.GetByIdAsync(dto.EmployeeId.Value, cancellationToken)
                    ?? throw new BadRequestException($"Employee {dto.EmployeeId.Value} does not exist.");

                var alreadyLinked = await _userRepository.AnyAsync(
                    u => u.EmployeeId == dto.EmployeeId.Value, cancellationToken);
                if (alreadyLinked)
                    throw new BadRequestException("This employee is already linked to another account.");
            }

            var employeeRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == Roles.Employee, cancellationToken)
                ?? throw new AppException("Default 'Employee' role not found. Run DB seeder.");

            var user = new User
            {
                UserName = dto.UserName.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FirstName = dto.FirstName?.Trim(),
                LastName = dto.LastName?.Trim(),
                IsActive = true,
                EmployeeId = dto.EmployeeId
            };

            await _userRepository.AddAsync(user, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await _userRepository.AssignRoleAsync(user.Id, employeeRole.Id, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "REGISTER", nameof(User), user.Id.ToString(),
                $"Registered user '{user.UserName}'", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return BuildAuthResponse(user, new[] { employeeRole.Name });
        }

        public async Task<AuthResponseDto> LoginAsync(
            LoginRequestDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var user = await _userRepository.GetByUserNameOrEmailWithRolesAsync(
                dto.UserNameOrEmail, cancellationToken);

            if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                _logger.LogWarning("Failed login attempt for '{Identifier}'", dto.UserNameOrEmail);
                throw new UnauthorizedException("Invalid username or password.");
            }

            if (!user.IsActive)
                throw new UnauthorizedException("Account is disabled.");

            user.LastLoginAt = DateTime.UtcNow;
            _userRepository.Update(user);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogAsync(
                "LOGIN", nameof(User), user.Id.ToString(),
                $"User '{user.UserName}' logged in", 200, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
            return BuildAuthResponse(user, roles);
        }

        public async Task LogoutAsync(int userId, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
                ?? throw new NotFoundException(nameof(User), userId);

            user.RefreshTokenVersion = (user.RefreshTokenVersion ?? 0) + 1;
            _userRepository.Update(user);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "LOGOUT", nameof(User), user.Id.ToString(),
                $"User '{user.UserName}' logged out", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task ChangePasswordAsync(
            int userId,
            ChangePasswordRequestDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
                ?? throw new NotFoundException(nameof(User), userId);

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                throw new BadRequestException("Current password is incorrect.");

            if (dto.NewPassword != dto.ConfirmNewPassword)
                throw new BadRequestException("New password and confirmation do not match.");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.RefreshTokenVersion = (user.RefreshTokenVersion ?? 0) + 1;
            _userRepository.Update(user);
            await _context.SaveChangesAsync(cancellationToken);

            await _auditService.LogCrudAsync(
                "CHANGE_PASSWORD", nameof(User), user.Id.ToString(),
                "Password changed", cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        private AuthResponseDto BuildAuthResponse(User user, IReadOnlyList<string> roles)
        {
            var (token, expiresAt) = _tokenService.GenerateAccessToken(user, roles);

            return new AuthResponseDto
            {
                UserId = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                FullName = string.Join(' ',
                    new[] { user.FirstName, user.LastName }
                        .Where(s => !string.IsNullOrWhiteSpace(s))),
                Roles = roles,
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresAtUtc = expiresAt,
                ExpiresIn = _tokenService.AccessTokenLifetimeSeconds
            };
        }
    }
}