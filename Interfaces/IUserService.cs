using ChildApp_BRD.DTOs;
using ChildApp_BRD.Models;

namespace ChildApp_BRD.Interfaces;

public interface IUserService
{
    Task<ApiResponseDto<UserDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<UserDto>>> GetAllAsync();
    Task<ApiResponseDto<UserDto>> CreateAsync(CreateUserDto createUserDto);
    Task<ApiResponseDto<UserDto>> UpdateAsync(int id, UpdateUserDto updateUserDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    Task<ApiResponseDto<LoginResponseDto>> LoginAsync(LoginDto loginDto);
    Task<ApiResponseDto<IEnumerable<UserDto>>> GetActiveUsersAsync();
    Task<ApiResponseDto<IEnumerable<UserDto>>> GetUsersByRoleAsync(int roleId);
    Task<ApiResponseDto<bool>> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
}
