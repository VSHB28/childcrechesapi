using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;
using ChildCreches.Utils;

namespace ChildCreches.Services;

public class UserService : BaseService<TblUser, UserDto, CreateUserDto, UpdateUserDto>, IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtHelper _jwtHelper;

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
    private readonly IMenuService _menuService;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UserService> logger, JwtHelper jwtHelper, IMenuService menuService)
        : base(unitOfWork.Repository<TblUser>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
        _jwtHelper = jwtHelper;
        _menuService = menuService;
    }

    public async Task<ApiResponseDto<UserDto>> GetByIdAsync(int id)
    {
        return await base.GetByIdAsync(id);
    }

    public async Task<ApiResponseDto<IEnumerable<UserDto>>> GetAllAsync()
    {
        return await base.GetAllAsync();
    }

    public override async Task<ApiResponseDto<UserDto>> CreateAsync(CreateUserDto createUserDto)
    {
        try
        {
            // Check if email already exists
            var existingUser = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.Email == createUserDto.Email);

            if (existingUser != null)
            {
                return ApiResponseDto<UserDto>.ErrorResponse("Email already exists", 400);
            }

            var user = _mapper.Map<TblUser>(createUserDto);

            // Hash password
            var (hash, salt) = PasswordHelper.HashPassword(createUserDto.Password);
            user.PasswordHash = hash;
            user.Salt = salt;

            await _unitOfWork.Repository<TblUser>().AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            return ApiResponseDto<UserDto>.SuccessResponse(userDto, "User created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user with email {Email}", createUserDto.Email);
            return ApiResponseDto<UserDto>.ErrorResponse("An error occurred while creating the user");
        }
    }

    public override async Task<ApiResponseDto<UserDto>> UpdateAsync(int id, UpdateUserDto updateUserDto)
    {
        try
        {
            // Get the existing user using AsNoTracking to avoid tracking conflicts
            var existingUser = await _unitOfWork.Repository<TblUser>()
                .GetByConditionNoTrackingAsync(u => u.UserId == id);

            if (existingUser == null)
            {
                return ApiResponseDto<UserDto>.ErrorResponse("User not found", 404);
            }

            // Map the DTO properties to the existing entity
            _mapper.Map(updateUserDto, existingUser);

            // Preserve audit fields
            existingUser.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);

            _unitOfWork.Repository<TblUser>().Update(existingUser);
            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(existingUser);
            return ApiResponseDto<UserDto>.SuccessResponse(userDto, "User updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {UserId}", id);
            return ApiResponseDto<UserDto>.ErrorResponse("An error occurred while updating the user");
        }
    }

    public override async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var result = await base.DeleteAsync(id);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID {UserId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the user");
        }
    }

    public async Task<ApiResponseDto<LoginResponseDto>> LoginAsync(LoginDto loginDto)
    {
        try
        {
            // Check if the input is an email or phone number
            bool isEmail = IsValidEmail(loginDto.EmailOrPhone);

            TblUser? user;

            if (isEmail)
            {
                // Login with email
                user = await _unitOfWork.Repository<TblUser>()
                    .GetByConditionAsync(u => u.Email == loginDto.EmailOrPhone);
            }
            else
            {
                // Login with phone number
                user = await _unitOfWork.Repository<TblUser>()
                    .GetByConditionAsync(u => u.MobileNumber == loginDto.EmailOrPhone);
            }

            if (user == null)
            {
                return ApiResponseDto<LoginResponseDto>.ErrorResponse("Invalid email/phone or password", 401);
            }

            if (!PasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash ?? string.Empty, user.Salt ?? string.Empty))
            {
                return ApiResponseDto<LoginResponseDto>.ErrorResponse("Invalid email/phone or password", 401);
            }

            if (user.IsActive != true)
            {
                return ApiResponseDto<LoginResponseDto>.ErrorResponse("Account is inactive", 401);
            }

            var token = _jwtHelper.GenerateToken(user);
            var response = new LoginResponseDto
            {
                Token = token
            };

            return ApiResponseDto<LoginResponseDto>.SuccessResponse(response, "Login successful");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for {EmailOrPhone}", loginDto.EmailOrPhone);
            return ApiResponseDto<LoginResponseDto>.ErrorResponse("An error occurred during login");
        }
    }

    public async Task<ApiResponseDto<LoginWithFlagResponseDto>> LoginWithMasterAsync(LoginWithFlagDto loginDto)
    {
        try
        {
            bool isEmail = IsValidEmail(loginDto.EmailOrPhone);
            TblUser? user;

            if (isEmail)
            {
                user = await _unitOfWork.Repository<TblUser>()
                    .GetByConditionAsync(u => u.Email == loginDto.EmailOrPhone);
            }
            else
            {
                user = await _unitOfWork.Repository<TblUser>()
                    .GetByConditionAsync(u => u.MobileNumber == loginDto.EmailOrPhone);
            }

            if (user == null)
            {
                return ApiResponseDto<LoginWithFlagResponseDto>.ErrorResponse("Invalid email/phone or password", 401);
            }

            if (!PasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash ?? string.Empty, user.Salt ?? string.Empty))
            {
                return ApiResponseDto<LoginWithFlagResponseDto>.ErrorResponse("Invalid email/phone or password", 401);
            }

            if (user.IsActive != true)
            {
                return ApiResponseDto<LoginWithFlagResponseDto>.ErrorResponse("Account is inactive", 401);
            }

            var token = _jwtHelper.GenerateToken(user);
            var userDto = _mapper.Map<UserDto>(user);
            var userApiResponse = _mapper.Map<UserApiResponseDto>(userDto);

            // Default: no master, no menus unless requested by flag
            object? master = null;
            var menus = new List<RoleMenuDto>();
            if (loginDto.Flag == 1)
            {
                var cache = await _unitOfWork.Repository<Tblusermastercache>()
                    .GetByConditionAsync(u => u.IsDeleted == false);
                if (cache != null)
                {
                    master = DeserializeAndMaybeUnwrap(cache.CachedJson);
                }
            }

            if (loginDto.Flag == 2)
            {
                var menusResult = await _menuService.GetMenusByRoleIdAsync((int)(user.RoleId ?? 0));
                menus = menusResult.Success && menusResult.Data != null ? menusResult.Data.ToList() : new List<RoleMenuDto>();
                var cache = await _unitOfWork.Repository<Tblusermastercache>()
                    .GetByConditionAsync(u => u.IsDeleted == false);
                if (cache != null)
                {
                    master = DeserializeAndMaybeUnwrap(cache.CachedJson);
                }
            }

            var response = new LoginWithFlagResponseDto
            {
                Token = token,
                User = userApiResponse,
                Menus = menus,
                Masterdata = master
            };

            return ApiResponseDto<LoginWithFlagResponseDto>.SuccessResponse(response, "Login successful");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for {EmailOrPhone}", loginDto.EmailOrPhone);
            return ApiResponseDto<LoginWithFlagResponseDto>.ErrorResponse("An error occurred during login");
        }
    }

    public async Task<ApiResponseDto<LoginWebResponseDto>> WebMasterDataAsync(int? userId)
    {
        try
        {
            var user = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.UserId == userId);

            if (user == null)
            {
                return ApiResponseDto<LoginWebResponseDto>.ErrorResponse("User not found", 401);
            }
            if (user.IsActive != true)
            {
                return ApiResponseDto<LoginWebResponseDto>.ErrorResponse("Account is inactive", 401);
            }
            var userDto = _mapper.Map<UserDto>(user);
            var userApiResponse = _mapper.Map<UserApiResponseDto>(userDto);
            var menusResult = await _menuService.GetMenusByRoleIdAsync((int)(user.RoleId ?? 0));
            var menus = menusResult.Success && menusResult.Data != null ? menusResult.Data.ToList() : new List<RoleMenuDto>();

            var response = new LoginWebResponseDto
            {
                User = userApiResponse,
                Menus = menus
            };

            return ApiResponseDto<LoginWebResponseDto>.SuccessResponse(response, "Web Master Data retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return ApiResponseDto<LoginWebResponseDto>.ErrorResponse("An error occurred during login");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<UserDto>>> GetActiveUsersAsync()
    {
        return await base.FindAsync(u => u.IsActive == true);
    }

    public async Task<ApiResponseDto<IEnumerable<UserDto>>> GetUsersByRoleAsync(int RoleId)
    {
        return await base.FindAsync(u => u.RoleId == RoleId);
    }

    public async Task<ApiResponseDto<bool>> ChangePasswordAsync(int UserId, ChangePasswordDto changePasswordDto)
    {
        try
        {
            var user = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.UserId == UserId);

            if (user == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("User not found", 404);
            }

            if (!PasswordHelper.VerifyPassword(changePasswordDto.CurrentPassword, user.PasswordHash ?? string.Empty, user.Salt ?? string.Empty))
            {
                return ApiResponseDto<bool>.ErrorResponse("Current password is incorrect", 400);
            }

            var (hash, salt) = PasswordHelper.HashPassword(changePasswordDto.NewPassword);
            user.PasswordHash = hash;
            user.Salt = salt;
            user.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);

            _unitOfWork.Repository<TblUser>().Update(user);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Password changed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password for user {UserId}", UserId);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while changing the password");
        }
    }


    public async Task<ApiResponseDto<IEnumerable<object>>> GetUserMasterCacheAsync()
    {
        try
        {
            var userCache = await _unitOfWork.Repository<Tblusermastercache>()
                .GetAllAsync();

            var userCacheDtos = userCache.Select(c => DeserializeAndMaybeUnwrap(c.CachedJson));
            return ApiResponseDto<IEnumerable<object>>.SuccessResponse(userCacheDtos, "User master cache retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user master cache");
            return ApiResponseDto<IEnumerable<object>>.ErrorResponse("An error occurred while retrieving user master cache");
        }
    }

    public async Task<ApiResponseDto<object>> GetUserMasterCacheByIdAsync(int userId)
    {
        try
        {
            var user = await _unitOfWork.Repository<TblUser>()
               .GetByIdAsync(userId);

            if (user == null)
            {
                return ApiResponseDto<object>.ErrorResponse("User not found", 404);
            }

            // Get the most recent master cache (since it's global, not user-specific)
            var userCache = await _unitOfWork.Repository<Tblusermastercache>()
                .GetByConditionAsync(u => u.IsDeleted == false && u.IsRefreshing == false);

            if (userCache == null)
            {
                return ApiResponseDto<object>.ErrorResponse("Master cache not found", 404);
            }

            var userDto = _mapper.Map<UserDto>(user);
            var userApiResponse = _mapper.Map<UserApiResponseDto>(userDto);

            var obj = DeserializeAndMaybeUnwrap(userCache.CachedJson);
            var response = new { user = userApiResponse, Masterdata = obj };
            return ApiResponseDto<object>.SuccessResponse(response, "User and cached data retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user master cache for user ID {UserId}", userId);
            return ApiResponseDto<object>.ErrorResponse("An error occurred while retrieving user master cache");
        }
    }

    private static object DeserializeAndMaybeUnwrap(string json)
    {
        try
        {
            if (string.IsNullOrEmpty(json))
            {
                return new { };
            }

            using var doc = System.Text.Json.JsonDocument.Parse(json);
            var root = doc.RootElement;
            
            if (root.ValueKind == System.Text.Json.JsonValueKind.Object && root.TryGetProperty("data", out var dataProp))
            {
                return System.Text.Json.JsonSerializer.Deserialize<object>(dataProp.GetRawText(), new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new { };
            }
            
            return System.Text.Json.JsonSerializer.Deserialize<object>(json, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new { };
        }
        catch (System.Text.Json.JsonException)
        {
            // If JSON parsing fails, return empty object
            return new { };
        }
        catch (Exception)
        {
            // For any other exception, return empty object
            return new { };
        }
    }
}
