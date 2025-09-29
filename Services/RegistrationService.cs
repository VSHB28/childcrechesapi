using AutoMapper;
using Microsoft.Extensions.Logging;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using ChildApp_BRD.Utils;

namespace ChildApp_BRD.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<RegistrationService> _logger;
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private const int OTP_EXPIRY_MINUTES = 10;

    public RegistrationService(
        IUnitOfWork unitOfWork, 
        IMapper mapper, 
        ILogger<RegistrationService> logger,
        IEmailService emailService,
        ISmsService smsService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
        _emailService = emailService;
        _smsService = smsService;
    }

    public async Task<ApiResponseDto<InitialRegistrationResponseDto>> InitiateRegistrationAsync(InitialRegistrationDto registrationDto)
    {
        try
        {
            // Check if user already exists in main table
            var existingUser = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.Email == registrationDto.Email);

            if (existingUser != null)
            {
                return ApiResponseDto<InitialRegistrationResponseDto>.ErrorResponse("Email already registered", 400);
            }

            // Check if there's already a pending registration
            var existingPending = await _unitOfWork.Repository<TblPendingRegistrationId>()
                .GetByConditionAsync(p => p.Email == registrationDto.Email);

            if (existingPending != null)
            {
                // Check if the existing registration has expired
                if (!OtpHelper.IsOtpExpired(registrationDto.Email, OTP_EXPIRY_MINUTES))
                {
                    return ApiResponseDto<InitialRegistrationResponseDto>.ErrorResponse(
                        "Registration already in progress. Please validate your OTP or wait for it to expire.", 400);
                }

                // Remove expired registration and clean up cache
                _unitOfWork.Repository<TblPendingRegistrationId>().Delete(existingPending);
                OtpTimestampCache.RemoveOtpTimestamp(registrationDto.Email);
            }

            // Create new pending registration
            var pendingRegistration = _mapper.Map<TblPendingRegistrationId>(registrationDto);
            
            // Hash password
            var (hash, salt) = PasswordHelper.HashPassword(registrationDto.Password);
            pendingRegistration.PasswordHash = hash;
            pendingRegistration.Salt = salt;

            // Store OTP creation timestamp in cache for precise expiry calculation
            var now = DateTime.UtcNow;
            OtpTimestampCache.SetOtpTimestamp(registrationDto.Email, now);

            // Generate OTP based on method
            decimal generatedOtp = OtpHelper.GenerateNumericOtp(6);
            bool otpSent = false;

            if (registrationDto.OtpMethod.ToLower() == "email")
            {
                pendingRegistration.OtpEmail = (int?)generatedOtp;
                otpSent = await _emailService.SendOtpEmailAsync(
                    registrationDto.Email, 
                    generatedOtp.ToString(), 
                    registrationDto.UserName);
            }
            else if (registrationDto.OtpMethod.ToLower() == "sms")
            {
                pendingRegistration.OtpMobile = (int?)generatedOtp;
                otpSent = await _smsService.SendOtpSmsAsync(
                    registrationDto.PhoneNumber, 
                    generatedOtp.ToString(), 
                    registrationDto.UserName);
            }

            if (!otpSent)
            {
                return ApiResponseDto<InitialRegistrationResponseDto>.ErrorResponse(
                    "Failed to send OTP. Please try again.", 500);
            }

            await _unitOfWork.Repository<TblPendingRegistrationId>().AddAsync(pendingRegistration);
            await _unitOfWork.SaveChangesAsync();

            var response = new InitialRegistrationResponseDto
            {
                Message = $"OTP sent successfully via {registrationDto.OtpMethod}",
                Email = registrationDto.Email,
                OtpMethod = registrationDto.OtpMethod,
                ExpiresAt = now.AddMinutes(OTP_EXPIRY_MINUTES)
            };

            return ApiResponseDto<InitialRegistrationResponseDto>.SuccessResponse(response, "Registration initiated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initiating registration for email {Email}", registrationDto.Email);
            return ApiResponseDto<InitialRegistrationResponseDto>.ErrorResponse("An error occurred while initiating registration");
        }
    }

    public async Task<ApiResponseDto<OtpValidationResponseDto>> ValidateOtpAsync(ValidateOtpDto validateOtpDto)
    {
        try
        {
            var pendingRegistration = await _unitOfWork.Repository<TblPendingRegistrationId>()
                .GetByConditionAsync(p => p.Email == validateOtpDto.Email);

            if (pendingRegistration == null)
            {
                return ApiResponseDto<OtpValidationResponseDto>.ErrorResponse("No pending registration found", 404);
            }

            // Check if OTP has expired
            if (OtpHelper.IsOtpExpired(validateOtpDto.Email, OTP_EXPIRY_MINUTES))
            {
                _unitOfWork.Repository<TblPendingRegistrationId>().Delete(pendingRegistration);
                await _unitOfWork.SaveChangesAsync();
                OtpTimestampCache.RemoveOtpTimestamp(validateOtpDto.Email); // Clean up cache
                return ApiResponseDto<OtpValidationResponseDto>.ErrorResponse("OTP has expired. Please restart registration.", 400);
            }

            // Validate OTP
            bool isValidEmail = OtpHelper.ValidateOtp(validateOtpDto.Otp, pendingRegistration.OtpEmail);
            bool isValidMobile = OtpHelper.ValidateOtp(validateOtpDto.Otp, pendingRegistration.OtpMobile);

            if (!isValidEmail && !isValidMobile)
            {
                return ApiResponseDto<OtpValidationResponseDto>.ErrorResponse("Invalid OTP", 400);
            }

            // Clear the validated OTP
            if (isValidEmail)
                pendingRegistration.OtpEmail = null;
            if (isValidMobile)
                pendingRegistration.OtpMobile = null;

            _unitOfWork.Repository<TblPendingRegistrationId>().Update(pendingRegistration);
            await _unitOfWork.SaveChangesAsync();

            var response = new OtpValidationResponseDto
            {
                Message = "OTP validated successfully. You can now complete your registration.",
                Email = validateOtpDto.Email,
                IsValidated = true
            };

            return ApiResponseDto<OtpValidationResponseDto>.SuccessResponse(response, "OTP validated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating OTP for email {Email}", validateOtpDto.Email);
            return ApiResponseDto<OtpValidationResponseDto>.ErrorResponse("An error occurred while validating OTP");
        }
    }

    public async Task<ApiResponseDto<UserDto>> CompleteRegistrationAsync(CompleteRegistrationDto completeRegistrationDto)
    {
        try
        {
            var pendingRegistration = await _unitOfWork.Repository<TblPendingRegistrationId>()
                .GetByConditionAsync(p => p.Email == completeRegistrationDto.Email);

            if (pendingRegistration == null)
            {
                return ApiResponseDto<UserDto>.ErrorResponse("No pending registration found", 404);
            }

            // Check if OTP is validated (both should be null after validation)
            if (pendingRegistration.OtpEmail != null && pendingRegistration.OtpMobile != null)
            {
                return ApiResponseDto<UserDto>.ErrorResponse("Please validate your OTP first", 400);
            }

            // Check if registration has expired
            if (OtpHelper.IsOtpExpired(completeRegistrationDto.Email, OTP_EXPIRY_MINUTES))
            {
                _unitOfWork.Repository<TblPendingRegistrationId>().Delete(pendingRegistration);
                await _unitOfWork.SaveChangesAsync();
                OtpTimestampCache.RemoveOtpTimestamp(completeRegistrationDto.Email); // Clean up cache
                return ApiResponseDto<UserDto>.ErrorResponse("Registration has expired. Please restart registration.", 400);
            }

            // Create user in main table
            var user = new TblUser
            {
                Email = pendingRegistration.Email,
                UserName = pendingRegistration.UserName ?? string.Empty,
                MobileNumber = pendingRegistration.MobileNumber,
                PasswordHash = pendingRegistration.PasswordHash,
                Salt = pendingRegistration.Salt ?? string.Empty,
                PatnerId = (int?)completeRegistrationDto.PatnerId,
                RoleId = (int?)completeRegistrationDto.RoleId,
                IsEmailVerified = pendingRegistration.OtpEmail == null,
                IsMobileVerfied = pendingRegistration.OtpMobile == null,
                IsActive = true,
                IsOtpUsed = false,
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                CreatedBy = 1 // System user
            };

            await _unitOfWork.Repository<TblUser>().AddAsync(user);
            
            // Remove from pending registration and clean up cache
            _unitOfWork.Repository<TblPendingRegistrationId>().Delete(pendingRegistration);
            OtpTimestampCache.RemoveOtpTimestamp(completeRegistrationDto.Email);
            
            await _unitOfWork.SaveChangesAsync();

            // Send welcome email
            await _emailService.SendWelcomeEmailAsync(user.Email, user.UserName);

            var userDto = _mapper.Map<UserDto>(user);
            return ApiResponseDto<UserDto>.SuccessResponse(userDto, "Registration completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing registration for email {Email}", completeRegistrationDto.Email);
            return ApiResponseDto<UserDto>.ErrorResponse("An error occurred while completing registration");
        }
    }

    public async Task<ApiResponseDto<RegistrationStatusDto>> GetRegistrationStatusAsync(string email)
    {
        try
        {
            var pendingRegistration = await _unitOfWork.Repository<TblPendingRegistrationId>()
                .GetByConditionAsync(p => p.Email == email);

            if (pendingRegistration == null)
            {
                return ApiResponseDto<RegistrationStatusDto>.ErrorResponse("No pending registration found", 404);
            }

            var statusDto = _mapper.Map<RegistrationStatusDto>(pendingRegistration);
            return ApiResponseDto<RegistrationStatusDto>.SuccessResponse(statusDto, "Registration status retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting registration status for email {Email}", email);
            return ApiResponseDto<RegistrationStatusDto>.ErrorResponse("An error occurred while getting registration status");
        }
    }

    public async Task<ApiResponseDto<bool>> ResendOtpAsync(string email, string otpMethod)
    {
        try
        {
            var pendingRegistration = await _unitOfWork.Repository<TblPendingRegistrationId>()
                .GetByConditionAsync(p => p.Email == email);

            if (pendingRegistration == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("No pending registration found", 404);
            }

            // Generate new OTP
            decimal newOtp = OtpHelper.GenerateNumericOtp(6);
            bool otpSent = false;

            if (otpMethod.ToLower() == "email")
            {
                pendingRegistration.OtpEmail = (int?)newOtp;
                otpSent = await _emailService.SendOtpEmailAsync(email, newOtp.ToString(), pendingRegistration.UserName ?? "User");
            }
            else if (otpMethod.ToLower() == "sms")
            {
                pendingRegistration.OtpMobile = (int?)newOtp;
                otpSent = await _smsService.SendOtpSmsAsync(
                    pendingRegistration.MobileNumber ?? string.Empty, 
                    newOtp.ToString(), 
                    pendingRegistration.UserName ?? "User");
            }

            if (!otpSent)
            {
                return ApiResponseDto<bool>.ErrorResponse("Failed to send OTP. Please try again.", 500);
            }

            // Update creation time to extend expiry and cache timestamp
            var now = DateTime.UtcNow;
            pendingRegistration.CreatedAt = DateOnly.FromDateTime(now);
            OtpTimestampCache.SetOtpTimestamp(email, now);
            
            _unitOfWork.Repository<TblPendingRegistrationId>().Update(pendingRegistration);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, $"OTP resent successfully via {otpMethod}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resending OTP for email {Email}", email);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while resending OTP");
        }
    }

    public async Task<ApiResponseDto<bool>> CancelRegistrationAsync(string email)
    {
        try
        {
            var pendingRegistration = await _unitOfWork.Repository<TblPendingRegistrationId>()
                .GetByConditionAsync(p => p.Email == email);

            if (pendingRegistration == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("No pending registration found", 404);
            }

            _unitOfWork.Repository<TblPendingRegistrationId>().Delete(pendingRegistration);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Registration cancelled successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling registration for email {Email}", email);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while cancelling registration");
        }
    }
}
