using EMS.API.Exceptions;
using EMS.API.Security;
using System.Security.Claims;

namespace EMS.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        private const string EmployeeIdClaimType = "employeeId";

        public static bool IsAuthenticated(this ClaimsPrincipal? principal)
            => principal?.Identity?.IsAuthenticated == true;

        public static int? GetUserIdOrNull(this ClaimsPrincipal? principal)
        {
            var raw = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) ? id : null;
        }

        public static int GetUserId(this ClaimsPrincipal? principal)
        {
            return principal.GetUserIdOrNull()
                ?? throw new UnauthorizedException("Unable to identify the current user.");
        }

        public static string? GetUserNameOrNull(this ClaimsPrincipal? principal)
            => principal?.FindFirstValue(ClaimTypes.Name);

        public static string? GetEmailOrNull(this ClaimsPrincipal? principal)
            => principal?.FindFirstValue(ClaimTypes.Email);

        public static int? GetEmployeeIdOrNull(this ClaimsPrincipal? principal)
        {
            var raw = principal?.FindFirstValue(EmployeeIdClaimType);
            return int.TryParse(raw, out var id) ? id : null;
        }

        public static int GetEmployeeId(this ClaimsPrincipal? principal)
        {
            return principal.GetEmployeeIdOrNull()
                ?? throw new UnauthorizedException("This account is not linked to an employee record.");
        }

        public static bool IsInRole(this ClaimsPrincipal? principal, string role)
            => principal?.IsInRole(role) == true;

        public static bool IsAdmin(this ClaimsPrincipal? principal)
            => principal.IsInRole(Roles.Admin);

        public static bool IsHr(this ClaimsPrincipal? principal)
            => principal.IsInRole(Roles.HR);

        public static bool IsHrOrAdmin(this ClaimsPrincipal? principal)
            => principal.IsInRole(Roles.Admin) || principal.IsInRole(Roles.HR);

        public static bool CanActOnEmployee(this ClaimsPrincipal? principal, int targetEmployeeId)
        {
            if (principal is null) return false;
            if (principal.IsHrOrAdmin()) return true;

            var ownId = principal.GetEmployeeIdOrNull();
            return ownId.HasValue && ownId.Value == targetEmployeeId;
        }

        public static IReadOnlyList<string> GetRoles(this ClaimsPrincipal? principal)
        {
            if (principal is null) return Array.Empty<string>();

            return principal.FindAll(ClaimTypes.Role)
                .Select(c => c.Value)
                .Distinct()
                .ToList();
        }
    }
}