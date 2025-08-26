using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using System.Security.Claims;

namespace ChildApp_BRD.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = "Bearer")] // Require JWT authentication by default, but allow specific endpoints to be anonymous
    public class AccountApiController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountApiController> _logger;

        public AccountApiController(IAccountService accountService, ILogger<AccountApiController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous] // Allow anonymous access for login
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
        {
            try
            {
                var (response, errorMessage) = await _accountService.LoginAsync(request);
                
                if (response == null)
                {
                    _logger.LogWarning("Login failed for username: {Username}. Reason: {Reason}", request.Username, errorMessage);
                    return Unauthorized(new { message = errorMessage });
                }
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for username: {Username}", request.Username);
                return StatusCode(500, new { message = "An error occurred during login" });
            }
        }

        [HttpPost("initiate-registration")]
        [AllowAnonymous] // Allow anonymous access for registration
        public async Task<ActionResult<InitiateRegistrationResponseDto>> InitiateRegistration(InitiateRegistrationRequestDto request)
        {
            try
            {
                var response = await _accountService.InitiateRegistrationAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration initiation for email: {Email}", request.Email);
                return StatusCode(500, new InitiateRegistrationResponseDto
                {
                    Success = false,
                    Message = "An error occurred during registration initiation"
                });
            }
        }

        [HttpPost("complete-registration")]
        [AllowAnonymous] // Allow anonymous access for completing registration
        public async Task<ActionResult<UserDto>> CompleteRegistration(CompleteRegistrationRequestDto request)
        {
            try
            {
                var (userDto, errorMessage) = await _accountService.CompleteRegistrationAsync(request);
                
                if (userDto == null)
                {
                    return BadRequest(new { message = errorMessage });
                }
                
                _logger.LogInformation("User {Username} registered successfully", userDto.Username);
                return CreatedAtAction(nameof(Login), new { id = userDto.UserId }, userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration completion for email: {Email}", request.Email);
                return StatusCode(500, new { message = "An error occurred during registration completion" });
            }
        }

        [HttpPost("register")]
        [AllowAnonymous] // Allow anonymous access for registration
        public async Task<ActionResult<UserDto>> Register(RegisterRequestDto request)
        {
            try
            {
                var (userDto, errorMessage) = await _accountService.RegisterAsync(request);
                
                if (userDto == null)
                {
                    return BadRequest(new { message = errorMessage });
                }
                
                _logger.LogInformation("User {Username} registered successfully", userDto.Username);
                return CreatedAtAction(nameof(Login), new { id = userDto.UserId }, userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for username: {Username}", request.Username);
                return StatusCode(500, new { message = "An error occurred during registration" });
            }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequestDto request)
        {
            try
            {
                var userIdClaim = User.FindFirst("UserId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var errorMessage = await _accountService.ChangePasswordAsync(userId, request);
                
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    return BadRequest(new { message = errorMessage });
                }

                return Ok(new { message = "Password changed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during password change");
                return StatusCode(500, new { message = "An error occurred while changing password" });
            }
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetProfile()
        {
            try
            {
                var userIdClaim = User.FindFirst("UserId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var (userDto, errorMessage) = await _accountService.GetProfileAsync(userId);
                
                if (userDto == null)
                {
                    return NotFound(new { message = errorMessage });
                }

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user profile");
                return StatusCode(500, new { message = "An error occurred while getting profile" });
            }
        }
    }
}


