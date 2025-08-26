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
    public class TblCommanApiController : ControllerBase
    {
        private readonly ITblCommanService _tblCommanService;
        private readonly ILogger<TblCommanApiController> _logger;

        public TblCommanApiController(ITblCommanService tblCommanService, ILogger<TblCommanApiController> logger)
        {
            _tblCommanService = tblCommanService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TblCommanDto>>> GetAll()
        {
            var records = await _tblCommanService.GetAllAsync();
            return Ok(records);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TblCommanDto>> Get(int id)
        {
            var record = await _tblCommanService.GetByIdAsync(id);
            if (record == null)
                return NotFound(new { message = "Record not found" });
            return Ok(record);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTblCommanDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var record = await _tblCommanService.CreateAsync(createDto, "API_USER");
            return Ok(record);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTblCommanDto updateDto)
        {
            if (id != updateDto.Id)
                return BadRequest(new { message = "Invalid record ID" });
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var record = await _tblCommanService.UpdateAsync(updateDto, "API_USER");
            return Ok(record);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _tblCommanService.DeleteAsync(id, "API_USER");
            if (result)
                return Ok(new { message = "Record deleted successfully" });
            else
                return BadRequest(new { message = "Failed to delete record" });
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<TblCommanDto>>> GetActiveRecords()
        {
            var records = await _tblCommanService.GetActiveAsync();
            return Ok(records);
        }

        [HttpGet("search")]
        public ActionResult<IEnumerable<TblCommanDto>> SearchRecords([FromQuery] string query, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            // Note: SearchRecordsAsync method not available in current service interface
            return BadRequest(new { message = "Search functionality not available in current service" });
        }

        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> CheckExists(int id)
        {
            var exists = await _tblCommanService.ExistsAsync(id);
            return Ok(new { exists });
        }
    }
}
