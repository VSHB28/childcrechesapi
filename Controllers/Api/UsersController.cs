using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;

namespace ChildApp_BRD.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users
    /// </summary>
    /// <returns>List of users</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<UserDto>>>> GetUsers()
    {
        var result = await _userService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> GetUser(int id)
    {
        var result = await _userService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    /// <param name="createUserDto">User creation data</param>
    /// <returns>Created user</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> CreateUser(CreateUserDto createUserDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            var errorResponse = ApiResponseDto<UserDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _userService.CreateAsync(createUserDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="updateUserDto">User update data</param>
    /// <returns>Updated user</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> UpdateUser(int id, UpdateUserDto updateUserDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            var errorResponse = ApiResponseDto<UserDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _userService.UpdateAsync(id, updateUserDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteUser(int id)
    {
        var result = await _userService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get active users only
    /// </summary>
    /// <returns>List of active users</returns>
    [HttpGet("active")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<UserDto>>>> GetActiveUsers()
    {
        var result = await _userService.GetActiveUsersAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get users by role
    /// </summary>
    /// <param name="roleId">Role ID</param>
    /// <returns>List of users in the specified role</returns>
    [HttpGet("by-role/{roleId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<UserDto>>>> GetUsersByRole(int roleId)
    {
        var result = await _userService.GetUsersByRoleAsync(roleId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Change user password
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="changePasswordDto">Password change data</param>
    /// <returns>Success status</returns>
    [HttpPost("{userId}/change-password")]
    public async Task<ActionResult<ApiResponseDto<bool>>> ChangePassword(int userId, ChangePasswordDto changePasswordDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            var errorResponse = ApiResponseDto<bool>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _userService.ChangePasswordAsync(userId, changePasswordDto);
        return StatusCode(result.StatusCode, result);
    }
}
