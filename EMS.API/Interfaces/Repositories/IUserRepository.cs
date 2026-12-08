using EMS.API.Entities;

namespace EMS.API.Interfaces.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByUserNameOrEmailWithRolesAsync(
            string userNameOrEmail,
            CancellationToken cancellationToken = default);

        Task<User?> GetWithRolesAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> ExistsByUserNameAsync(
            string userName,
            int? excludeId = null,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByEmailAsync(
            string email,
            int? excludeId = null,
            CancellationToken cancellationToken = default);

        Task AssignRoleAsync(int userId, int roleId, CancellationToken cancellationToken = default);

        Task RemoveRoleAsync(int userId, int roleId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<string>> GetRoleNamesAsync(int userId, CancellationToken cancellationToken = default);
    }
}
