using Microsoft.AspNetCore.Mvc;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserService userService, ILogger<AuthController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// User login
    /// </summary>
    /// <param name="loginDto">Login credentials</param>
    /// <returns>Login response with token</returns>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponseDto<LoginResponseDto>>> Login(LoginDto loginDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            var errorResponse = ApiResponseDto<LoginResponseDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _userService.LoginAsync(loginDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// User registration
    /// </summary>
    /// <param name="createUserDto">User registration data</param>
    /// <returns>Created user</returns>
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> Register(CreateUserDto createUserDto)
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
}
