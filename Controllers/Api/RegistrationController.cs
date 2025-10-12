using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class RegistrationController : ControllerBase
{
    private readonly IRegistrationService _registrationService;
    private readonly ILogger<RegistrationController> _logger;

    public RegistrationController(IRegistrationService registrationService, ILogger<RegistrationController> logger)
    {
        _registrationService = registrationService;
        _logger = logger;
    }


    [HttpPost("initiate")]
    public async Task<ActionResult<ApiResponseDto<InitialRegistrationResponseDto>>> InitiateRegistration(InitialRegistrationDto registrationDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            var errorResponse = ApiResponseDto<InitialRegistrationResponseDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }
        var result = await _registrationService.InitiateRegistrationAsync(registrationDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("validate-and-complete")]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> ValidateAndCompleteRegistration(ValidateAndCompleteRegistrationDto validateAndCompleteDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            var errorResponse = ApiResponseDto<UserDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }
        var result = await _registrationService.ValidateAndCompleteRegistrationAsync(validateAndCompleteDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("status/{email}")]
    public async Task<ActionResult<ApiResponseDto<RegistrationStatusDto>>> GetRegistrationStatus(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            var errorResponse = ApiResponseDto<RegistrationStatusDto>.ErrorResponse("Email is required");
            return BadRequest(errorResponse);
        }
        var result = await _registrationService.GetRegistrationStatusAsync(email);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("resend-otp")]
    public async Task<ActionResult<ApiResponseDto<bool>>> ResendOtp([FromBody] ResendOtpDto resendOtpDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            var errorResponse = ApiResponseDto<bool>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }
        var result = await _registrationService.ResendOtpAsync(resendOtpDto.Email, resendOtpDto.OtpMethod);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("cancel/{email}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> CancelRegistration(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            var errorResponse = ApiResponseDto<bool>.ErrorResponse("Email is required");
            return BadRequest(errorResponse);
        }
        var result = await _registrationService.CancelRegistrationAsync(email);
        return StatusCode(result.StatusCode, result);
    }
}

// Additional DTO for resend OTP
public class ResendOtpDto
{
    public string Email { get; set; } = string.Empty;
    public string OtpMethod { get; set; } = string.Empty; // "email" or "sms"
}
