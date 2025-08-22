using ChildApp_BRD.Models;

namespace ChildApp_BRD.Interfaces
{
    /// <summary>
    /// User-specific repository interface for additional user operations
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetUserWithDetailsAsync(int userId);
        Task<IEnumerable<User>> GetUsersWithDetailsAsync();
        Task<bool> IsUsernameExistsAsync(string username, int? excludeUserId = null);
        Task<bool> IsEmailExistsAsync(string email, int? excludeUserId = null);
        Task<IEnumerable<User>> GetActiveUsersAsync();
        Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId);
    }
}
