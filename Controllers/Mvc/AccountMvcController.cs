using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChildApp_BRD.Controllers.Mvc
{
    /// <summary>
    /// MVC Controller for Account Management (Web Interface)
    /// </summary>
    public class AccountMvcController : BaseController
    {
        private readonly IAccountService _accountService;
        private new readonly ILogger<AccountMvcController> _logger;

        public AccountMvcController(IAccountService accountService, ILogger<AccountMvcController> logger, IMenuService menuService)
            : base(logger, menuService)
        {
            _accountService = accountService;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequestDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _accountService.LoginAsync(model);

                if (result.Item1 != null)
                {
                    var response = result.Item1;
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, response.User.UserId.ToString()),
                        new Claim(ClaimTypes.Name, response.User.Username),
                        new Claim(ClaimTypes.Email, response.User.Email)
                    };

                    // Add role claims for authorization
                    foreach (var role in response.Roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role.RoleName));
                    }

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = false,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(10)
                    };

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity), authProperties);

                    _logger.LogInformation("User {Username} logged in successfully", model.Username);

                    SetSuccessMessage("Login successful! Welcome back.");
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", result.Item2 ?? "Invalid login attempt.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login attempt for {Username}", model.Username);
                ModelState.AddModelError("", "An error occurred during login. Please try again.");
                return View(model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            _logger.LogInformation("Register GET action called");
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(InitiateRegistrationRequestDto model)
        {
            _logger.LogInformation("Register POST action called for email: {Email}", model?.Email ?? "null");
            
            if (model == null)
            {
                _logger.LogWarning("Registration model is null");
                return View();
            }
            
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Registration model validation failed");
                return View(model);
            }

            try
            {
                _logger.LogInformation("Calling InitiateRegistrationAsync for email: {Email}", model.Email);
                var result = await _accountService.InitiateRegistrationAsync(model);

                if (result.Success)
                {
                    _logger.LogInformation("Registration initiation successful for email: {Email}", model.Email);
                    SetSuccessMessage("Registration initiated! Please check your email for the verification code.");
                    return RedirectToAction("VerifyRegistration", new { email = model.Email });
                }
                else
                {
                    _logger.LogWarning("Registration initiation failed for email: {Email}, Message: {Message}", model.Email, result.Message ?? "Unknown error");
                    ModelState.AddModelError("", result.Message ?? "Registration failed");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for {Email}", model.Email);
                ModelState.AddModelError("", "An error occurred during registration. Please try again.");
                return View(model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult DirectRegister()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DirectRegister(RegisterRequestDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _accountService.RegisterAsync(model);

                if (result.Item1 != null)
                {
                    SetSuccessMessage("Registration completed successfully! You can now log in.");
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", result.Item2 ?? "Registration failed.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during direct registration for {Email}", model.Email);
                ModelState.AddModelError("", "An error occurred during registration. Please try again.");
                return View(model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult VerifyRegistration(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                SetErrorMessage("Email parameter is required.");
                return RedirectToAction("Register");
            }

            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyRegistration(CompleteRegistrationRequestDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _accountService.CompleteRegistrationAsync(model);

                if (result.Item1 != null)
                {
                    SetSuccessMessage("Registration completed successfully! You can now log in.");
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", result.Item2 ?? "Verification failed.");
                    ViewBag.Email = model.Email;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration verification for {Email}", model.Email);
                ModelState.AddModelError("", "An error occurred during verification. Please try again.");
                ViewBag.Email = model.Email;
                return View(model);
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                _logger.LogInformation("User logged out successfully");
                SetSuccessMessage("You have been logged out successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                SetErrorMessage("An error occurred during logout.");
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            try
            {
                var userId = int.Parse(User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _accountService.GetProfileAsync(userId);

                if (result.Item1 != null)
                {
                    return View(result.Item1);
                }
                else
                {
                    SetErrorMessage(result.Item2 ?? "Unable to load profile.");
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading profile");
                SetErrorMessage("An error occurred while loading your profile.");
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> MakeTestAdmin()
        {
            try
            {
                // This is a development helper - remove in production
                var result = await _accountService.MakeUserAdminAsync("test");
                if (result)
                {
                    SetSuccessMessage("User 'test' is now an Administrator! Please login again to see the changes.");
                    return RedirectToAction("Login");
                }
                else
                {
                    SetErrorMessage("Failed to make user admin. User might not exist.");
                    return RedirectToAction("Login");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error making user admin");
                SetErrorMessage("Error occurred while making user admin.");
                return RedirectToAction("Login");
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DebugRoleMenus()
        {
            try
            {
                var result = await _accountService.DebugRoleMenuDataAsync();
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error debugging role menu data");
                return Json(new { success = false, error = ex.Message });
            }
        }
    }
}
