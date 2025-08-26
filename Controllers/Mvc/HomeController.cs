using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChildApp_BRD.Controllers.Mvc
{
    public class HomeController : BaseController
    {
        private new readonly IMenuService _menuService;
        private new readonly ILogger<HomeController> _logger;

        public HomeController(IMenuService menuService, ILogger<HomeController> logger) 
            : base(logger, menuService)
        {
            _menuService = menuService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            // If user is not authenticated, redirect to login
            if (User?.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "AccountMvc");
            }

            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                {
                    LogWarning("User ID claim not found or invalid, redirecting to login");
                    return RedirectToAction("Login", "AccountMvc");
                }
                
                // Log user roles for debugging
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                _logger.LogInformation("User {UserId} has roles: {Roles}", userId, string.Join(", ", userRoles));
                
                // Menu loading is now handled by BaseController
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                SetErrorMessage("Error loading dashboard. Please try again.");
                return View();
            }
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult UnderDevelopment()
        {
            return View("~/Views/Shared/UnderDevelopment.cshtml");
        }
    }
}
