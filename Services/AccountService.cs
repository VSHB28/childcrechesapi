using AutoMapper;
using ChildApp_BRD.Data;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using ChildApp_BRD.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChildApp_BRD.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtHelper _jwtHelper;
        private readonly ILogger<AccountService> _logger;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;

        public AccountService(ApplicationDbContext context, JwtHelper jwtHelper, ILogger<AccountService> logger, IEmailService emailService, IMapper mapper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
            _logger = logger;
            _emailService = emailService;
            _mapper = mapper;
        }

        public async Task<(LoginResponseDto?, string?)> LoginAsync(LoginRequestDto request)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserDetail)
                    .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);

                if (user == null)
                {
                    _logger.LogWarning("Login attempt with invalid username: {Username}", request.Username);
                    return (null, "Invalid username or password");
                }

                if (!PasswordHelper.VerifyPassword(request.Password, user.Salt, user.PasswordHash))
                {
                    _logger.LogWarning("Login attempt with invalid password for user: {Username}", request.Username);
                    return (null, "Invalid username or password");
                }

                var userRoles = await _context.UserRoles
                    .Where(ur => ur.UserId == user.UserId && ur.IsActive)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.RoleId, (ur, r) => r)
                    .ToListAsync();

                var roles = userRoles.Select(r => r.RoleName).ToList();
                var roleDtos = _mapper.Map<List<RoleDto>>(userRoles);

                var menus = await GetUserMenusWithPermissions(user.UserId);
                var token = _jwtHelper.GenerateToken(user, roles);
                var expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(60));

                var response = new LoginResponseDto
                {
                    Token = token,
                    Expires = expires,
                    User = _mapper.Map<UserDto>(user),
                    Roles = roleDtos,
                    Menus = menus
                };

                _logger.LogInformation("User {Username} logged in successfully", user.Username);
                return (response, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for username: {Username}", request.Username);
                return (null, "An error occurred during login");
            }
        }

        public async Task<InitiateRegistrationResponseDto> InitiateRegistrationAsync(InitiateRegistrationRequestDto request)
        {
            try
            {
                if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                {
                    return new InitiateRegistrationResponseDto { Success = false, Message = "Username already exists" };
                }

                if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                {
                    return new InitiateRegistrationResponseDto { Success = false, Message = "Email already exists" };
                }

                var existingPending = await _context.PendingRegistrations
                    .FirstOrDefaultAsync(pr => pr.Email == request.Email || pr.Username == request.Username);

                if (existingPending != null)
                {
                    _context.PendingRegistrations.Remove(existingPending);
                    await _context.SaveChangesAsync();
                }

                var otp = new Random().Next(100000, 999999);
                var otpExpiryTime = DateTime.UtcNow.AddMinutes(5);

                var pendingRegistration = new PendingRegistration
                {
                    Email = request.Email,
                    Username = request.Username,
                    Otp = otp,
                    OtpExpiresAt = otpExpiryTime,
                    CreatedAt = DateTime.UtcNow,
                    PasswordHash = string.Empty,
                    Salt = string.Empty
                };

                _context.PendingRegistrations.Add(pendingRegistration);
                await _context.SaveChangesAsync();

                var emailSent = await _emailService.SendOtpEmailAsync(request.Email, otp, request.Username);

                if (!emailSent)
                {
                    _logger.LogWarning("Failed to send OTP email to {Email}, but registration initiated", request.Email);
                }

                _logger.LogInformation("Registration OTP sent to email: {Email}", request.Email);

                return new InitiateRegistrationResponseDto
                {
                    Success = true,
                    Message = $"OTP sent to {request.Email}. Please verify to complete registration.",
                    OtpExpiryAt = otpExpiryTime
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration initiation for email: {Email}", request.Email);
                return new InitiateRegistrationResponseDto { Success = false, Message = "An error occurred during registration initiation" };
            }
        }

        public async Task<(UserDto?, string?)> CompleteRegistrationAsync(CompleteRegistrationRequestDto request)
        {
            try
            {
                var pendingRegistration = await _context.PendingRegistrations
                    .FirstOrDefaultAsync(pr => pr.Email == request.Email &&
                                             pr.Username == request.Username &&
                                             !pr.IsOtpUsed);

                if (pendingRegistration == null)
                {
                    return (null, "No pending registration found or OTP already used");
                }

                if (pendingRegistration.OtpExpiresAt < DateTime.UtcNow)
                {
                    return (null, "OTP has expired. Please initiate registration again.");
                }

                if (pendingRegistration.Otp != request.Otp)
                {
                    return (null, "Invalid OTP");
                }

                if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                {
                    return (null, "Username already exists");
                }

                if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                {
                    return (null, "Email already exists");
                }

                var (hash, salt) = PasswordHelper.CreatePasswordHash(request.Password);

                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = hash,
                    Salt = salt,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(request.FirstName) || !string.IsNullOrEmpty(request.LastName) || !string.IsNullOrEmpty(request.PhoneNumber))
                {
                    var userDetail = new UserDetail
                    {
                        UserId = user.UserId,
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        PhoneNumber = request.PhoneNumber,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.UserDetails.Add(userDetail);
                    await _context.SaveChangesAsync();
                }

                var userRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "User");
                if (userRole != null)
                {
                    _context.UserRoles.Add(new UserRole
                    {
                        UserId = user.UserId,
                        RoleId = userRole.RoleId,
                        AssignedAt = DateTime.UtcNow,
                        IsActive = true
                    });
                    await _context.SaveChangesAsync();
                }

                pendingRegistration.IsOtpUsed = true;
                _context.PendingRegistrations.Remove(pendingRegistration);
                await _context.SaveChangesAsync();

                var userDto = _mapper.Map<UserDto>(user);

                _logger.LogInformation("User {Username} registered successfully", user.Username);
                return (userDto, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration completion for email: {Email}", request.Email);
                return (null, "An error occurred during registration completion");
            }
        }

        public async Task<(UserDto?, string?)> RegisterAsync(RegisterRequestDto request)
        {
            try
            {
                if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                {
                    return (null, "Username already exists");
                }

                if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                {
                    return (null, "Email already exists");
                }

                var (hash, salt) = PasswordHelper.CreatePasswordHash(request.Password);

                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = hash,
                    Salt = salt,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(request.FirstName) || !string.IsNullOrEmpty(request.LastName) || !string.IsNullOrEmpty(request.PhoneNumber))
                {
                    var userDetail = new UserDetail
                    {
                        UserId = user.UserId,
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        PhoneNumber = request.PhoneNumber,
                        CreatedAt = DateTime.UtcNow,
                    };

                    _context.UserDetails.Add(userDetail);
                    await _context.SaveChangesAsync();
                }

                var userRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "User");
                if (userRole != null)
                {
                    _context.UserRoles.Add(new UserRole
                    {
                        UserId = user.UserId,
                        RoleId = userRole.RoleId,
                        AssignedAt = DateTime.UtcNow,
                        IsActive = true
                    });
                    await _context.SaveChangesAsync();
                }

                var userDto = _mapper.Map<UserDto>(user);

                _logger.LogInformation("User {Username} registered successfully", user.Username);
                return (userDto, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for username: {Username}", request.Username);
                return (null, "An error occurred during registration");
            }
        }

        public async Task<string?> ChangePasswordAsync(int userId, ChangePasswordRequestDto request)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return "User not found";
                }

                if (!PasswordHelper.VerifyPassword(request.CurrentPassword, user.Salt, user.PasswordHash))
                {
                    return "Current password is incorrect";
                }

                var (hash, salt) = PasswordHelper.CreatePasswordHash(request.NewPassword);

                user.PasswordHash = hash;
                user.Salt = salt;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Password changed successfully for user {Username}", user.Username);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during password change");
                return "An error occurred while changing password";
            }
        }

        public async Task<(UserDto?, string?)> GetProfileAsync(int userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserDetail)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                {
                    return (null, "User not found");
                }

                var userDto = _mapper.Map<UserDto>(user);

                return (userDto, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user profile");
                return (null, "An error occurred while getting profile");
            }
        }

        private async Task<List<MenuDto>> GetUserMenusWithPermissions(int userId)
        {
            var userMenus = await _context.UserMenus
                .Where(um => um.UserId == userId && um.IsActive)
                .Join(_context.Menus, um => um.MenuId, m => m.MenuId, (um, m) => new { um, m })
                .Where(x => x.m.IsActive)
                .Select(x => new MenuDto
                {
                    MenuId = x.m.MenuId,
                    MenuName = x.m.MenuName,
                    MenuUrl = x.m.MenuUrl,
                    MenuIcon = x.m.MenuIcon,
                    ParentMenuId = x.m.ParentMenuId,
                    DisplayOrder = x.m.DisplayOrder,
                    IsActive = x.m.IsActive,
                    CreatedAt = x.m.CreatedAt.ToString(),
                    UpdatedAt = x.m.UpdatedAt.HasValue ? x.m.UpdatedAt.Value.ToString() : string.Empty,
                    Permission = new MenuPermissionDto
                    {
                        CanView = x.um.CanView,
                        CanCreate = x.um.CanCreate,
                        CanEdit = x.um.CanEdit,
                        CanDelete = x.um.CanDelete
                    }
                })
                .ToListAsync();

            var roleMenus = await _context.UserRoles
                .Where(ur => ur.UserId == userId && ur.IsActive)
                .Join(_context.RoleMenus, ur => ur.RoleId, rm => rm.RoleId, (ur, rm) => rm)
                .Where(rm => rm.IsActive)
                .Join(_context.Menus, rm => rm.MenuId, m => m.MenuId, (rm, m) => new { rm, m })
                .Where(x => x.m.IsActive)
                .Select(x => new MenuDto
                {
                    MenuId = x.m.MenuId,
                    MenuName = x.m.MenuName,
                    MenuUrl = x.m.MenuUrl,
                    MenuIcon = x.m.MenuIcon,
                    ParentMenuId = x.m.ParentMenuId,
                    DisplayOrder = x.m.DisplayOrder,
                    IsActive = x.m.IsActive,
                    CreatedAt = x.m.CreatedAt.ToString(),
                    UpdatedAt = x.m.UpdatedAt.HasValue ? x.m.UpdatedAt.Value.ToString() : string.Empty,
                    Permission = new MenuPermissionDto
                    {
                        CanView = x.rm.CanView,
                        CanCreate = x.rm.CanCreate,
                        CanEdit = x.rm.CanEdit,
                        CanDelete = x.rm.CanDelete
                    }
                })
                .ToListAsync();

            var allMenus = new Dictionary<int, MenuDto>();

            foreach (var menu in roleMenus)
            {
                allMenus[menu.MenuId] = menu;
            }

            foreach (var menu in userMenus)
            {
                allMenus[menu.MenuId] = menu;
            }

            return allMenus.Values.OrderBy(m => m.DisplayOrder).ToList();
        }

        public async Task<bool> MakeUserAdminAsync(string username)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
                if (user == null)
                {
                    _logger.LogWarning("User {Username} not found", username);
                    return false;
                }

                var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Administrator");
                if (adminRole == null)
                {
                    _logger.LogWarning("Administrator role not found");
                    return false;
                }

                // Remove existing roles
                var existingRoles = await _context.UserRoles.Where(ur => ur.UserId == user.UserId).ToListAsync();
                _context.UserRoles.RemoveRange(existingRoles);

                // Add Administrator role
                var userRole = new UserRole
                {
                    UserId = user.UserId,
                    RoleId = adminRole.RoleId,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User {Username} has been made an Administrator", username);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error making user {Username} an admin", username);
                return false;
            }
        }

        public async Task<object> DebugRoleMenuDataAsync()
        {
            try
            {
                var roles = await _context.Roles.ToListAsync();
                var menus = await _context.Menus.ToListAsync();
                var roleMenus = await _context.RoleMenus
                    .Include(rm => rm.Role)
                    .Include(rm => rm.Menu)
                    .ToListAsync();

                return new
                {
                    TotalRoles = roles.Count,
                    TotalMenus = menus.Count,
                    TotalRoleMenus = roleMenus.Count,
                    Roles = roles.Select(r => new { r.RoleId, r.RoleName, r.IsActive }),
                    Menus = menus.Take(5).Select(m => new { m.MenuId, m.MenuName, m.IsActive }),
                    RoleMenus = roleMenus.Take(10).Select(rm => new 
                    { 
                        rm.RoleMenuId, 
                        RoleName = rm.Role.RoleName, 
                        MenuName = rm.Menu.MenuName, 
                        rm.CanView, 
                        rm.CanCreate, 
                        rm.CanEdit, 
                        rm.CanDelete, 
                        rm.IsActive 
                    })
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error debugging role menu data");
                return new { error = ex.Message };
            }
        }
    }
}
