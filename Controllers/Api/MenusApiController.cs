using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace ChildApp_BRD.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")] // Explicitly use JWT Bearer authentication
    public class MenusApiController : ControllerBase
    {
        private readonly IMenuService _menuService;
        private readonly ILogger<MenusApiController> _logger;

        public MenusApiController(IMenuService menuService, ILogger<MenusApiController> logger)
        {
            _menuService = menuService;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<MenuDto>> GetAll()
        {
            // Note: This gets all menus, not user-specific menus
            // You might want to add a GetAllMenusAsync method to IMenuService
            // For now, using GetUserMenusAsync with a default user ID or modify as needed
            return BadRequest(new { message = "GetAll menus method not available in current service" });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MenuDto>> Get(int id)
        {
            var menu = await _menuService.GetMenuByIdAsync(id);
            if (menu == null)
                return NotFound(new { message = "Menu not found" });
            return Ok(menu);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMenuDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _menuService.AddMenuAsync(createDto);
            if (result)
                return Ok(new { message = "Menu created successfully" });
            else
                return BadRequest(new { message = "Failed to create menu" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMenuDto updateDto)
        {
            if (id != updateDto.MenuId)
                return BadRequest(new { message = "Invalid menu ID" });
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _menuService.UpdateMenuAsync(updateDto);
            if (result)
                return Ok(new { message = "Menu updated successfully" });
            else
                return BadRequest(new { message = "Failed to update menu" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _menuService.DeleteMenuAsync(id);
            if (result)
                return Ok(new { message = "Menu deleted successfully" });
            else
                return BadRequest(new { message = "Failed to delete menu" });
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<MenuDto>>> GetUserMenus(int userId)
        {
            var menus = await _menuService.GetUserMenusAsync(userId);
            return Ok(menus);
        }

        [HttpGet("hierarchical/{userId}")]
        public async Task<ActionResult<IEnumerable<MenuDto>>> GetHierarchicalMenus(int userId)
        {
            var menus = await _menuService.GetHierarchicalMenusAsync(userId);
            return Ok(menus);
        }
    }
}
