using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using ChildApp_BRD.Utils;

namespace ChildApp_BRD.Services
{
    /// <summary>
    /// User service implementation with business logic
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRepository<UserDetail> _userDetailRepository;
        private readonly IRepository<UserRole> _userRoleRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IUserRepository userRepository,
            IRepository<UserDetail> userDetailRepository,
            IRepository<UserRole> userRoleRepository,
            IMapper mapper,
            ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _userDetailRepository = userDetailRepository;
            _userRoleRepository = userRoleRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                return _mapper.Map<IEnumerable<UserDto>>(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users");
                throw;
            }
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                return user != null ? _mapper.Map<UserDto>(user) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by ID {UserId}", id);
                throw;
            }
        }

        public async Task<UserDto> CreateAsync(CreateUserDto createDto)
        {
            try
            {
                // Validate username and email uniqueness
                if (await _userRepository.IsUsernameExistsAsync(createDto.Username))
                {
                    throw new InvalidOperationException("Username already exists");
                }

                if (await _userRepository.IsEmailExistsAsync(createDto.Email))
                {
                    throw new InvalidOperationException("Email already exists");
                }

                // Create user entity
                var user = _mapper.Map<User>(createDto);
                
                // Create password hash
                var (hash, salt) = PasswordHelper.CreatePasswordHash(createDto.Password);
                user.PasswordHash = hash;
                user.Salt = salt;
                user.CreatedAt = DateTime.UtcNow;

                // Add user
                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();

                // Create user detail if provided
                if (createDto.UserDetail != null)
                {
                    var userDetail = _mapper.Map<UserDetail>(createDto.UserDetail);
                    userDetail.UserId = user.UserId;
                    userDetail.CreatedAt = DateTime.UtcNow;

                    await _userDetailRepository.AddAsync(userDetail);
                    await _userDetailRepository.SaveChangesAsync();
                }

                // Assign roles
                if (createDto.RoleIds?.Any() == true)
                {
                    var userRoles = createDto.RoleIds.Select(roleId => new UserRole
                    {
                        UserId = user.UserId,
                        RoleId = roleId,
                        AssignedAt = DateTime.UtcNow,
                        IsActive = true
                    });

                    await _userRoleRepository.AddRangeAsync(userRoles);
                    await _userRoleRepository.SaveChangesAsync();
                }

                // Return created user with details
                var createdUser = await _userRepository.GetByIdAsync(user.UserId);
                var result = _mapper.Map<UserDto>(createdUser);

                _logger.LogInformation("User {Username} created successfully with ID {UserId}", user.Username, user.UserId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user {Username}", createDto.Username);
                throw;
            }
        }

        public async Task<UserDto> UpdateAsync(int id, UpdateUserDto updateDto)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    throw new InvalidOperationException("User not found");
                }

                // Validate username and email uniqueness
                if (await _userRepository.IsUsernameExistsAsync(updateDto.Username, id))
                {
                    throw new InvalidOperationException("Username already exists");
                }

                if (await _userRepository.IsEmailExistsAsync(updateDto.Email, id))
                {
                    throw new InvalidOperationException("Email already exists");
                }

                // Update user
                _mapper.Map(updateDto, user);
                user.UpdatedAt = DateTime.UtcNow;

                _userRepository.Update(user);

                // Update user detail
                if (updateDto.UserDetail != null)
                {
                    var existingUserDetail = await _userDetailRepository.FirstOrDefaultAsync(ud => ud.UserId == id);
                    
                    if (existingUserDetail != null)
                    {
                        _mapper.Map(updateDto.UserDetail, existingUserDetail);
                        existingUserDetail.UpdatedAt = DateTime.UtcNow;
                        _userDetailRepository.Update(existingUserDetail);
                    }
                    else
                    {
                        var newUserDetail = _mapper.Map<UserDetail>(updateDto.UserDetail);
                        newUserDetail.UserId = id;
                        newUserDetail.CreatedAt = DateTime.UtcNow;
                        await _userDetailRepository.AddAsync(newUserDetail);
                    }
                }

                // Update roles
                if (updateDto.RoleIds != null)
                {
                    var existingRoles = await _userRoleRepository.FindAsync(ur => ur.UserId == id);
                    _userRoleRepository.DeleteRange(existingRoles);

                    var newUserRoles = updateDto.RoleIds.Select(roleId => new UserRole
                    {
                        UserId = id,
                        RoleId = roleId,
                        AssignedAt = DateTime.UtcNow,
                        IsActive = true
                    });

                    await _userRoleRepository.AddRangeAsync(newUserRoles);
                }

                await _userRepository.SaveChangesAsync();

                // Return updated user
                var updatedUser = await _userRepository.GetByIdAsync(id);
                var result = _mapper.Map<UserDto>(updatedUser);

                _logger.LogInformation("User {UserId} updated successfully", id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return false;
                }

                _userRepository.Delete(user);
                await _userRepository.SaveChangesAsync();

                _logger.LogInformation("User {UserId} deleted successfully", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", id);
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _userRepository.AnyAsync(u => u.UserId == id);
        }

        public async Task<(IEnumerable<UserDto> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
        {
            try
            {
                var totalCount = await _userRepository.CountAsync();
                var users = await _userRepository.GetPagedAsync(page, pageSize, u => u.CreatedAt, false);
                var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);

                return (userDtos, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting paged users");
                throw;
            }
        }

        public async Task<UserDto?> GetByUsernameAsync(string username)
        {
            try
            {
                var user = await _userRepository.GetByUsernameAsync(username);
                return user != null ? _mapper.Map<UserDto>(user) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by username {Username}", username);
                throw;
            }
        }

        public async Task<UserDto?> GetByEmailAsync(string email)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(email);
                return user != null ? _mapper.Map<UserDto>(user) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by email {Email}", email);
                throw;
            }
        }

        public async Task<bool> IsUsernameAvailableAsync(string username, int? excludeUserId = null)
        {
            return !await _userRepository.IsUsernameExistsAsync(username, excludeUserId);
        }

        public async Task<bool> IsEmailAvailableAsync(string email, int? excludeUserId = null)
        {
            return !await _userRepository.IsEmailExistsAsync(email, excludeUserId);
        }

        public async Task<IEnumerable<UserDto>> GetActiveUsersAsync()
        {
            try
            {
                var users = await _userRepository.GetActiveUsersAsync();
                return _mapper.Map<IEnumerable<UserDto>>(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active users");
                throw;
            }
        }

        public async Task<IEnumerable<UserDto>> GetUsersByRoleAsync(int roleId)
        {
            try
            {
                var users = await _userRepository.GetUsersByRoleAsync(roleId);
                return _mapper.Map<IEnumerable<UserDto>>(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users by role {RoleId}", roleId);
                throw;
            }
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return false;
                }

                // Verify current password
                if (!PasswordHelper.VerifyPassword(currentPassword, user.PasswordHash, user.Salt))
                {
                    return false;
                }

                // Create new password hash
                var (hash, salt) = PasswordHelper.CreatePasswordHash(newPassword);
                user.PasswordHash = hash;
                user.Salt = salt;
                user.UpdatedAt = DateTime.UtcNow;

                _userRepository.Update(user);
                await _userRepository.SaveChangesAsync();

                _logger.LogInformation("Password changed for user {UserId}", userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> AssignRoleAsync(int userId, int roleId)
        {
            try
            {
                // Check if role assignment already exists
                var existingAssignment = await _userRoleRepository.FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
                if (existingAssignment != null)
                {
                    if (!existingAssignment.IsActive)
                    {
                        existingAssignment.IsActive = true;
                        existingAssignment.AssignedAt = DateTime.UtcNow;
                        _userRoleRepository.Update(existingAssignment);
                        await _userRoleRepository.SaveChangesAsync();
                    }
                    return true;
                }

                var userRole = new UserRole
                {
                    UserId = userId,
                    RoleId = roleId,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = true
                };

                await _userRoleRepository.AddAsync(userRole);
                await _userRoleRepository.SaveChangesAsync();

                _logger.LogInformation("Role {RoleId} assigned to user {UserId}", roleId, userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning role {RoleId} to user {UserId}", roleId, userId);
                throw;
            }
        }

        public async Task<bool> RemoveRoleAsync(int userId, int roleId)
        {
            try
            {
                var userRole = await _userRoleRepository.FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
                if (userRole == null)
                {
                    return false;
                }

                _userRoleRepository.Delete(userRole);
                await _userRoleRepository.SaveChangesAsync();

                _logger.LogInformation("Role {RoleId} removed from user {UserId}", roleId, userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing role {RoleId} from user {UserId}", roleId, userId);
                throw;
            }
        }
    }
}
