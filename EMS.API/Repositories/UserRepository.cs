using EMS.API.Data;
using EMS.API.Entities;
using EMS.API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUserNameOrEmailWithRolesAsync(
            string userNameOrEmail,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userNameOrEmail))
                return null;

            var normalized = userNameOrEmail.Trim().ToLowerInvariant();

            return await DbSet
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(
                    u => u.UserName.ToLower() == normalized ||
                         u.Email.ToLower() == normalized,
                    cancellationToken);
        }

        public async Task<User?> GetWithRolesAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public async Task<bool> ExistsByUserNameAsync(
            string userName,
            int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return false;

            var normalized = userName.Trim().ToLowerInvariant();

            return await DbSet
                .AnyAsync(u =>
                        u.UserName.ToLower() == normalized &&
                        (!excludeId.HasValue || u.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task<bool> ExistsByEmailAsync(
            string email,
            int? excludeId = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var normalized = email.Trim().ToLowerInvariant();

            return await DbSet
                .AnyAsync(u =>
                        u.Email.ToLower() == normalized &&
                        (!excludeId.HasValue || u.Id != excludeId.Value),
                    cancellationToken);
        }

        public async Task AssignRoleAsync(
            int userId,
            int roleId,
            CancellationToken cancellationToken = default)
        {
            var exists = await Context.UserRoles
                .AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId, cancellationToken);

            if (exists)
                return;

            await Context.UserRoles.AddAsync(new UserRole
            {
                UserId = userId,
                RoleId = roleId,
                AssignedAt = DateTime.UtcNow
            }, cancellationToken);
        }

        public async Task RemoveRoleAsync(
            int userId,
            int roleId,
            CancellationToken cancellationToken = default)
        {
            var userRole = await Context.UserRoles
                .FirstOrDefaultAsync(
                    ur => ur.UserId == userId && ur.RoleId == roleId,
                    cancellationToken);

            if (userRole is not null)
                Context.UserRoles.Remove(userRole);
        }

        public async Task<IReadOnlyList<string>> GetRoleNamesAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            return await Context.UserRoles
                .AsNoTracking()
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.Role.Name)
                .ToListAsync(cancellationToken);
        }
    }
}