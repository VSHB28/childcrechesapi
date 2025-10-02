using ChildCreches.DTOs;
using ChildCreches.Models;

namespace ChildCreches.Interfaces;

public interface IUserService
{
    Task<ApiResponseDto<UserDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<UserDto>>> GetAllAsync();
    Task<ApiResponseDto<UserDto>> CreateAsync(CreateUserDto createUserDto);
    Task<ApiResponseDto<UserDto>> UpdateAsync(int id, UpdateUserDto updateUserDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    Task<ApiResponseDto<LoginResponseDto>> LoginAsync(LoginDto loginDto);
    Task<ApiResponseDto<IEnumerable<UserDto>>> GetActiveUsersAsync();
    Task<ApiResponseDto<IEnumerable<UserDto>>> GetUsersByRoleAsync(int RoleId);
    Task<ApiResponseDto<bool>> ChangePasswordAsync(int UserId, ChangePasswordDto changePasswordDto);
}
