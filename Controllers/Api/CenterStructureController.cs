using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class CenterStructureController : ControllerBase
{
    private readonly ICenterStructureService _centerService;

    public CenterStructureController(ICenterStructureService centerService)
    {
        _centerService = centerService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CenterStructure>>> GetCenters()
    {
        var centers = await _centerService.GetAllCentersAsync();
        return Ok(centers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CenterStructure>> GetCenter(int id)
    {
        var center = await _centerService.GetCenterByIdAsync(id);
        if (center == null)
            return NotFound();

        return Ok(center);
    }

    [HttpPost]
    public async Task<ActionResult<CenterStructure>> CreateCenter(CenterStructure center)
    {
        var createdCenter = await _centerService.CreateCenterAsync(center);
        return CreatedAtAction(nameof(GetCenter), new { id = createdCenter.CentreId }, createdCenter);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCenter(int id, CenterStructure center)
    {
        var updatedCenter = await _centerService.UpdateCenterAsync(id, center);
        if (updatedCenter == null)
            return NotFound();

        return Ok(updatedCenter);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCenter(int id)
    {
        var result = await _centerService.DeleteCenterAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}