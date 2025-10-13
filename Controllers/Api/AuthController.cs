using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    [HttpPost("loginwithflag")]
    public async Task<ActionResult<ApiResponseDto<LoginWithFlagResponseDto>>> LoginWithFlag(LoginWithFlagDto loginDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            var errorResponse = ApiResponseDto<LoginWithFlagResponseDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _userService.LoginWithMasterAsync(loginDto);
        return StatusCode(result.StatusCode, result);
    }



	[AllowAnonymous]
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

    [Authorize]
    [HttpGet("Download")]
    public IActionResult DownloadMasterData()
    {
        var userId = User.GetUserId();
        var roleId = User.GetRoleId();
        var patnerId = User.GetPatnerId();
        var userName = User.GetUserName();
        var email = User.GetEmail();

        if (userId == null)
            return Unauthorized("User ID not found in token.");

        var masterData = new
        {
            UserId = userId,
            RoleId = roleId,
            PatnerId = patnerId,
            UserName = userName,
            Email = email,
            Data = new[]
            {
                new { Id = 1, Name = "Facility" },
                new { Id = 2, Name = "Block" },
                new { Id = 3, Name = "District" }
            }
        };

        return Ok(masterData);
    }

    [Authorize]
    [HttpGet("WebMasterData")]
    public async Task<IActionResult> WebMasterDataAsync()
    {
        var userId = User.GetUserId();
        var result = await _userService.WebMasterDataAsync(userId);
        return StatusCode(result.StatusCode, result);
    }

    [Authorize]
    [HttpGet("GetUserMasterCache")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<object>>>> GetUserMasterCache()
    {
        var result = await _userService.GetUserMasterCacheAsync();
        return StatusCode(result.StatusCode, result);
    }

    [Authorize]
    [HttpGet("GetMasterCache")]
    public async Task<ActionResult<ApiResponseDto<object>>> GetMasterCache()
    {
        var id = User.GetUserId();
        if (id == null)
        {
            return Unauthorized("User ID not found in token.");
        }

        var result = await _userService.GetUserMasterCacheByIdAsync(id.Value);

        return StatusCode(result.StatusCode, result);
    }



}
