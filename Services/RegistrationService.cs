using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;
using ChildCreches.Utils;

namespace ChildCreches.Services;

public class RegistrationService : BaseService<TblPendingRegistration, RegistrationStatusDto, InitialRegistrationDto, InitialRegistrationDto>, IRegistrationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private const int OTP_EXPIRY_MINUTES = 10;

    public RegistrationService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<RegistrationService> logger,
        IEmailService emailService,
        ISmsService smsService)
        : base(unitOfWork.Repository<TblPendingRegistration>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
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

            // Check if phone number already exists in main table
            var existingPhoneUser = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.MobileNumber == registrationDto.PhoneNumber);

            if (existingPhoneUser != null)
            {
                return ApiResponseDto<InitialRegistrationResponseDto>.ErrorResponse("Phone number already registered", 400);
            }

            // Check if there's already a pending registration with this email
            var existingPending = await _unitOfWork.Repository<TblPendingRegistration>()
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
                _unitOfWork.Repository<TblPendingRegistration>().Delete(existingPending);
                OtpTimestampCache.RemoveOtpTimestamp(registrationDto.Email);
            }

            // Check if there's already a pending registration with this phone number
            var existingPendingPhone = await _unitOfWork.Repository<TblPendingRegistration>()
                .GetByConditionAsync(p => p.MobileNumber.ToString() == registrationDto.PhoneNumber);

            if (existingPendingPhone != null)
            {
                // Check if the existing registration has expired
                if (!OtpHelper.IsOtpExpired(existingPendingPhone.Email, OTP_EXPIRY_MINUTES))
                {
                    return ApiResponseDto<InitialRegistrationResponseDto>.ErrorResponse(
                        "Phone number already has a registration in progress. Please complete that registration or wait for it to expire.", 400);
                }

                // Remove expired registration and clean up cache
                _unitOfWork.Repository<TblPendingRegistration>().Delete(existingPendingPhone);
                OtpTimestampCache.RemoveOtpTimestamp(existingPendingPhone.Email);
            }

            // Create new pending registration
            var pendingRegistration = _mapper.Map<TblPendingRegistration>(registrationDto);

            // Explicitly set the mobile number since AutoMapper ignores it
            if (long.TryParse(registrationDto.PhoneNumber, out long mobileNumber))
            {
                pendingRegistration.MobileNumber = mobileNumber;
            }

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

            await _unitOfWork.Repository<TblPendingRegistration>().AddAsync(pendingRegistration);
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

    public async Task<ApiResponseDto<UserDto>> ValidateAndCompleteRegistrationAsync(ValidateAndCompleteRegistrationDto validateAndCompleteDto)
    {
        try
        {
            var pendingRegistration = await _unitOfWork.Repository<TblPendingRegistration>()
                .GetByConditionAsync(p => p.Email == validateAndCompleteDto.Email);

            if (pendingRegistration == null)
            {
                return ApiResponseDto<UserDto>.ErrorResponse("No pending registration found", 404);
            }

            // Check if OTP has expired
            if (OtpHelper.IsOtpExpired(validateAndCompleteDto.Email, OTP_EXPIRY_MINUTES))
            {
                _unitOfWork.Repository<TblPendingRegistration>().Delete(pendingRegistration);
                await _unitOfWork.SaveChangesAsync();
                OtpTimestampCache.RemoveOtpTimestamp(validateAndCompleteDto.Email);
                return ApiResponseDto<UserDto>.ErrorResponse("OTP has expired. Please restart registration.", 400);
            }

            // Validate OTP
            bool isValidEmail = OtpHelper.ValidateOtp(validateAndCompleteDto.Otp, pendingRegistration.OtpEmail);
            bool isValidMobile = OtpHelper.ValidateOtp(validateAndCompleteDto.Otp, pendingRegistration.OtpMobile);

            if (!isValidEmail && !isValidMobile)
            {
                return ApiResponseDto<UserDto>.ErrorResponse("Invalid OTP", 400);
            }

            // Create user in main table atomically with OTP validation
            var user = new TblUser
            {
                Email = pendingRegistration.Email,
                UserName = pendingRegistration.UserName ?? string.Empty,
                MobileNumber = pendingRegistration.MobileNumber?.ToString(),
                PasswordHash = pendingRegistration.PasswordHash,
                Salt = pendingRegistration.Salt ?? string.Empty,
                PatnerId = (int?)validateAndCompleteDto.PatnerId,
                RoleId = (int?)validateAndCompleteDto.RoleId,
                IsEmailVerified = isValidEmail,
                IsMobileVerfied = isValidMobile,
                IsActive = true,
                IsOtpUsed = false,
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                Createdby = 1 // System user
            };

            await _unitOfWork.Repository<TblUser>().AddAsync(user);

            // Remove from pending registration and clean up cache
            _unitOfWork.Repository<TblPendingRegistration>().Delete(pendingRegistration);
            OtpTimestampCache.RemoveOtpTimestamp(validateAndCompleteDto.Email);

            await _unitOfWork.SaveChangesAsync();

            // Send welcome email
            await _emailService.SendWelcomeEmailAsync(user.Email, user.UserName);

            var userDto = _mapper.Map<UserDto>(user);
            return ApiResponseDto<UserDto>.SuccessResponse(userDto, "Registration completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in validate and complete registration for email {Email}", validateAndCompleteDto.Email);
            return ApiResponseDto<UserDto>.ErrorResponse("An error occurred while completing registration");
        }
    }

    public async Task<ApiResponseDto<RegistrationStatusDto>> GetRegistrationStatusAsync(string email)
    {
        try
        {
            var pendingRegistration = await _unitOfWork.Repository<TblPendingRegistration>()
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
            var pendingRegistration = await _unitOfWork.Repository<TblPendingRegistration>()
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
                    pendingRegistration.MobileNumber?.ToString() ?? string.Empty,
                    newOtp.ToString(),
                    pendingRegistration.UserName ?? "User");
            }

            if (!otpSent)
            {
                return ApiResponseDto<bool>.ErrorResponse("Failed to send OTP. Please try again.", 500);
            }

            // Update creation time to extend expiry and cache timestamp
            var now = DateTime.UtcNow;
            pendingRegistration.CreatedAt = now;
            OtpTimestampCache.SetOtpTimestamp(email, now);

            _unitOfWork.Repository<TblPendingRegistration>().Update(pendingRegistration);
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
            var pendingRegistration = await _unitOfWork.Repository<TblPendingRegistration>()
                .GetByConditionAsync(p => p.Email == email);

            if (pendingRegistration == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("No pending registration found", 404);
            }

            _unitOfWork.Repository<TblPendingRegistration>().Delete(pendingRegistration);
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
