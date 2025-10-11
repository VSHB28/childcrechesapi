using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using ChildCreches.Utils;

namespace ChildCreches.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;
    private readonly JwtHelper _jwtHelper;
    private readonly IMenuService _menuService;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UserService> logger, JwtHelper jwtHelper, IMenuService menuService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
        _jwtHelper = jwtHelper;
        _menuService = menuService;
    }

    public async Task<ApiResponseDto<UserDto>> GetByIdAsync(int id)
    {
        try
        {
            var user = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.UserId == id);

            if (user == null)
            {
                return ApiResponseDto<UserDto>.ErrorResponse("User not found", 404);
            }

            var userDto = _mapper.Map<UserDto>(user);
            return ApiResponseDto<UserDto>.SuccessResponse(userDto, "User retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with ID {UserId}", id);
            return ApiResponseDto<UserDto>.ErrorResponse("An error occurred while retrieving the user");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<UserDto>>> GetAllAsync()
    {
        try
        {
            var users = await _unitOfWork.Repository<TblUser>()
                .GetAllAsync();

            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            return ApiResponseDto<IEnumerable<UserDto>>.SuccessResponse(userDtos, "Users retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all users");
            return ApiResponseDto<IEnumerable<UserDto>>.ErrorResponse("An error occurred while retrieving users");
        }
    }

    public async Task<ApiResponseDto<UserDto>> CreateAsync(CreateUserDto createUserDto)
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

    public async Task<ApiResponseDto<UserDto>> UpdateAsync(int id, UpdateUserDto updateUserDto)
    {
        try
        {
            var user = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.UserId == id);

            if (user == null)
            {
                return ApiResponseDto<UserDto>.ErrorResponse("User not found", 404);
            }

            _mapper.Map(updateUserDto, user);

            _unitOfWork.Repository<TblUser>().Update(user);
            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            return ApiResponseDto<UserDto>.SuccessResponse(userDto, "User updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {UserId}", id);
            return ApiResponseDto<UserDto>.ErrorResponse("An error occurred while updating the user");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var user = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.UserId == id);

            if (user == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("User not found", 404);
            }

            _unitOfWork.Repository<TblUser>().Delete(user);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "User deleted successfully");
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
            var user = await _unitOfWork.Repository<TblUser>()
                .GetByConditionAsync(u => u.Email == loginDto.Email);

            if (user == null)
            {
                return ApiResponseDto<LoginResponseDto>.ErrorResponse("Invalid email or password", 401);
            }

            if (!PasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash ?? string.Empty, user.Salt ?? string.Empty))
            {
                return ApiResponseDto<LoginResponseDto>.ErrorResponse("Invalid email or password", 401);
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
            _logger.LogError(ex, "Error during login for email {Email}", loginDto.Email);
            return ApiResponseDto<LoginResponseDto>.ErrorResponse("An error occurred during login");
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
            var menusResult = await _menuService.GetMenusByRoleIdAsync((int)(user.RoleId ?? 0));
            var menus = menusResult.Success && menusResult.Data != null ? menusResult.Data.ToList() : new List<RoleMenuDto>();

            var response = new LoginWebResponseDto
            {
                User = userDto,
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
        try
        {
            var users = await _unitOfWork.Repository<TblUser>()
                .GetAllByConditionAsync(u => u.IsActive == true);

            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            return ApiResponseDto<IEnumerable<UserDto>>.SuccessResponse(userDtos, "Active users retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active users");
            return ApiResponseDto<IEnumerable<UserDto>>.ErrorResponse("An error occurred while retrieving active users");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<UserDto>>> GetUsersByRoleAsync(int RoleId)
    {
        try
        {
            var users = await _unitOfWork.Repository<TblUser>()
                .GetAllByConditionAsync(u => u.RoleId == RoleId);

            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            return ApiResponseDto<IEnumerable<UserDto>>.SuccessResponse(userDtos, "Users by role retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users by role {RoleId}", RoleId);
            return ApiResponseDto<IEnumerable<UserDto>>.ErrorResponse("An error occurred while retrieving users by role");
        }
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

            var userCache = await _unitOfWork.Repository<Tblusermastercache>()
                .GetByConditionAsync(u => u.IsDeleted == false);

            if (userCache == null)
            {
                return ApiResponseDto<object>.ErrorResponse("User master cache not found", 404);
            }



            var userDto = _mapper.Map<UserDto>(user);

            var obj = DeserializeAndMaybeUnwrap(userCache.CachedJson);
            var response = new { user = userDto, Masterdata = obj };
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
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind == System.Text.Json.JsonValueKind.Object && root.TryGetProperty("data", out var dataProp))
        {
            return System.Text.Json.JsonSerializer.Deserialize<object>(dataProp.GetRawText(), new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }
        return System.Text.Json.JsonSerializer.Deserialize<object>(json, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}
