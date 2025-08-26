using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using ChildApp_BRD.Utils;

namespace ChildApp_BRD.Controllers.Mvc
{
    [Authorize(Roles = "Administrator,Developer")]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;
        private new readonly ILogger<UsersController> _logger;

        public UsersController(
            IUserService userService,
            IRoleService roleService,
            ILogger<UsersController> logger,
            IMenuService menuService)
            : base(logger, menuService, roleService)
        {
            _userService = userService;
            _logger = logger;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            try
            {
                // Set breadcrumbs using BaseController helper
                SetBreadcrumbs(CreateCrudBreadcrumbs("User", "index"));

                var users = await _userService.GetAllAsync();
                return View(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                SetErrorMessage("Error retrieving users");
                return View(new List<UserDto>());
            }
        }

        // GET: Users/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                {
                    SetErrorMessage("User not found");
                    return RedirectToAction(nameof(Index));
                }

                // Set breadcrumbs using BaseController helper
                SetBreadcrumbs(CreateCrudBreadcrumbs("User", "details"));

                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user with ID: {UserId}", id);
                SetErrorMessage("Error retrieving user");
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Users/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                // Set breadcrumbs using BaseController helper
                SetBreadcrumbs(CreateCrudBreadcrumbs("User", "create"));
                
                // Set roles using BaseController helper
                await SetRolesViewBagAsync();
                
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create user page");
                SetErrorMessage("Error loading page");
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserDto createDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Generate salt and hash password
                    createDto.Salt = PasswordHelper.GenerateSalt();
                    createDto.PasswordHash = PasswordHelper.HashPassword(createDto.Password, createDto.Salt);
                    createDto.CreatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                    createDto.IsActive = true;
                    createDto.Isotpused = false;
                    createDto.Isloggedin = false;

                    var user = await _userService.CreateAsync(createDto);
                    SetSuccessMessage("User created successfully");
                    return RedirectToAction(nameof(Index));
                }

                await SetRolesViewBagAsync();
                return View(createDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                SetErrorMessage("Error creating user");
                await SetRolesViewBagAsync();
                return View(createDto);
            }
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                {
                    SetErrorMessage("User not found");
                    return RedirectToAction(nameof(Index));
                }

                var updateDto = new UpdateUserDto
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    RoleIds = user.RoleIds
                };

                // Set breadcrumbs using BaseController helper
                SetBreadcrumbs(CreateCrudBreadcrumbs("User", "edit"));

                await SetRolesViewBagAsync();
                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user for edit with ID: {UserId}", id);
                SetErrorMessage("Error retrieving user");
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateUserDto updateDto)
        {
            try
            {
                if (id != updateDto.UserId)
                {
                    SetErrorMessage("Invalid user ID");
                    return RedirectToAction(nameof(Index));
                }

                if (ModelState.IsValid)
                {
                    updateDto.UpdatedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                    await _userService.UpdateAsync(id, updateDto);
                    SetSuccessMessage("User updated successfully");
                    return RedirectToAction(nameof(Index));
                }

                await SetRolesViewBagAsync();
                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user with ID: {UserId}", id);
                SetErrorMessage("Error updating user");
                await SetRolesViewBagAsync();
                return View(updateDto);
            }
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                {
                    SetErrorMessage("User not found");
                    return RedirectToAction(nameof(Index));
                }

                // Set breadcrumbs using BaseController helper
                SetBreadcrumbs(CreateCrudBreadcrumbs("User", "delete"));

                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user for delete with ID: {UserId}", id);
                SetErrorMessage("Error retrieving user");
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _userService.DeleteAsync(id);
                SetSuccessMessage("User deleted successfully");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
                SetErrorMessage("Error deleting user");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}