using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]

public class CenterStructureController : ControllerBase
{
    private readonly ICenterStructureService _centerService;
    private readonly ILogger<CenterStructureController> _logger;

    public CenterStructureController(ICenterStructureService centerService, ILogger<CenterStructureController> logger)
    {
        _centerService = centerService;
        _logger = logger;
    }

    #region Basic CRUD Operations

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetAllCenters()
    {
        var result = await _centerService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<CenterStructureDto>>>> GetAllCentersPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _centerService.GetAllPaginatedAsync(pagination);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<CenterStructureDto>>> GetCenter(int id)
    {
        var result = await _centerService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<CenterStructureDto>>> CreateCenter([FromBody] CreateCenterStructureDto createDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return BadRequest(ApiResponseDto<CenterStructureDto>.ErrorResponse($"Validation failed: {string.Join(", ", errors)}", 400));
        }

        var result = await _centerService.CreateAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }



    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<CenterStructureDto>>> UpdateCenter(int id, [FromBody] UpdateCenterStructureDto updateDto)
    {
        var result = await _centerService.UpdateAsync(id, updateDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteCenter(int id)
    {
        var result = await _centerService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Status-based Operations


    [HttpGet("active")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetActiveCenters()
    {
        var result = await _centerService.GetActiveCentersAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("inactive")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetInactiveCenters()
    {
        var result = await _centerService.GetInactiveCentersAsync();
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("by-status/{status}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetCentersByStatus(string status)
    {
        var result = await _centerService.GetCentersByStatusAsync(status);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Location-based Operations

    [HttpGet("by-state/{stateId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetCentersByState(int stateId)
    {
        var result = await _centerService.GetCentersByStateAsync(stateId);
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("by-district/{districtId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetCentersByDistrict(int districtId)
    {
        var result = await _centerService.GetCentersByDistrictAsync(districtId);
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("by-block/{blockId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetCentersByBlock(int blockId)
    {
        var result = await _centerService.GetCentersByBlockAsync(blockId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-village/{villageId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetCentersByVillage(int villageId)
    {
        var result = await _centerService.GetCentersByVillageAsync(villageId);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Partner-based Operations

    [HttpGet("by-partner/{partnerId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetCentersByPartner(int partnerId)
    {
        var result = await _centerService.GetCentersByPartnerAsync(partnerId);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Search and List Operations


    [HttpGet("search")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> SearchCenters([FromQuery] string searchTerm)
    {
        var result = await _centerService.SearchCentersAsync(searchTerm);
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("list")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureListDto>>>> GetCentersList()
    {
        var result = await _centerService.GetCentersListAsync();
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Capacity-based Operations


    [HttpGet("by-capacity")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<CenterStructureDto>>>> GetCentersByCapacityRange([FromQuery] int minCapacity, [FromQuery] int maxCapacity)
    {
        var result = await _centerService.GetCentersByCapacityRangeAsync(minCapacity, maxCapacity);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

}