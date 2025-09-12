using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChildApp_BRD.Controllers.Api;

/// <summary>
/// API Controller for Location operations (States, Districts, Blocks, GPs)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LocationController : ControllerBase
{
    private readonly ILocationService _locationService;

    public LocationController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    /// <summary>
    /// Get all states
    /// </summary>
    [HttpGet("states")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationStateDto>>>> GetStates()
    {
        var result = await _locationService.GetStatesAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get districts by state ID
    /// </summary>
    [HttpGet("states/{stateId}/districts")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationDistrictDto>>>> GetDistrictsByStateId(int stateId)
    {
        var result = await _locationService.GetDistrictsByStateIdAsync(stateId);
        return Ok(result);
    }

    /// <summary>
    /// Get blocks by district ID
    /// </summary>
    [HttpGet("districts/{districtId}/blocks")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationBlockDto>>>> GetBlocksByDistrictId(int districtId)
    {
        var result = await _locationService.GetBlocksByDistrictIdAsync(districtId);
        return Ok(result);
    }

    /// <summary>
    /// Get GPs by block ID
    /// </summary>
    [HttpGet("blocks/{blockId}/gps")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationGpDto>>>> GetGpsByBlockId(int blockId)
    {
        var result = await _locationService.GetGpsByBlockIdAsync(blockId);
        return Ok(result);
    }
}
