using ChildApp_BRD.DTOs;
using ChildApp_BRD.Models;

namespace ChildApp_BRD.Interfaces
{
    /// <summary>
    /// User-specific service interface for user business logic
    /// </summary>
    public interface IUserService : IService<User, UserDto, CreateUserDto, UpdateUserDto>
    {
        Task<UserDto?> GetByUsernameAsync(string username);
        Task<UserDto?> GetByEmailAsync(string email);
        Task<bool> IsUsernameAvailableAsync(string username, int? excludeUserId = null);
        Task<bool> IsEmailAvailableAsync(string email, int? excludeUserId = null);
        Task<IEnumerable<UserDto>> GetActiveUsersAsync();
        Task<IEnumerable<UserDto>> GetUsersByRoleAsync(int roleId);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<bool> AssignRoleAsync(int userId, int roleId);
        Task<bool> RemoveRoleAsync(int userId, int roleId);
    }
}
