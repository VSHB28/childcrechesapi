using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Utils;
using Microsoft.AspNetCore.Authorization;

namespace ChildApp_BRD.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")] // Explicitly use JWT Bearer authentication
    public class UsersApiController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersApiController> _logger;

        public UsersApiController(IUserService userService, ILogger<UsersApiController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> Get(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound(new { message = "User not found" });
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            createDto.Salt = PasswordHelper.GenerateSalt();
            createDto.PasswordHash = PasswordHelper.HashPassword(createDto.Password, createDto.Salt);
            createDto.CreatedAt = System.DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            createDto.IsActive = true;
            createDto.Isotpused = false;
            createDto.Isloggedin = false;
            var user = await _userService.CreateAsync(createDto);
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto updateDto)
        {
            if (id != updateDto.UserId)
                return BadRequest(new { message = "Invalid user ID" });
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            updateDto.UpdatedAt = System.DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            await _userService.UpdateAsync(id, updateDto);
            return Ok(new { message = "User updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _userService.DeleteAsync(id);
            return Ok(new { message = "User deleted successfully" });
        }
    }
}
