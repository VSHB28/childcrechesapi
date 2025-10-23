using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class TblUsersGeographyController : ControllerBase
{
    private readonly ITblUsersGeographyService _mappingService;
    private readonly ILogger<TblUsersGeographyController> _logger;

    public TblUsersGeographyController(ITblUsersGeographyService mappingService, ILogger<TblUsersGeographyController> logger)
    {
        _mappingService = mappingService;
        _logger = logger;
    }

    #region Basic CRUD Operations

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetAllMappings()
    {
        var result = await _mappingService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<TblUsersGeographyDto>>>> GetAllMappingsPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _mappingService.GetAllPaginatedAsync(pagination);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<TblUsersGeographyDto>>> GetMapping(int id)
    {
        var result = await _mappingService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<TblUsersGeographyDto>>> CreateMapping([FromBody] CreateTblUsersGeographyDto createDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return BadRequest(ApiResponseDto<TblUsersGeographyDto>.ErrorResponse($"Validation failed: {string.Join(", ", errors)}", 400));
        }

        var result = await _mappingService.CreateAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<TblUsersGeographyDto>>> UpdateMapping(int id, [FromBody] UpdateTblUsersGeographyDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return BadRequest(ApiResponseDto<TblUsersGeographyDto>.ErrorResponse($"Validation failed: {string.Join(", ", errors)}", 400));
        }

        var result = await _mappingService.UpdateAsync(id, updateDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteMapping(int id)
    {
        var result = await _mappingService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Status-based Operations

    [HttpGet("active")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetActiveMappings()
    {
        var result = await _mappingService.GetActiveMappingsAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("inactive")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetInactiveMappings()
    {
        var result = await _mappingService.GetInactiveMappingsAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-status/{isActive}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByStatus(bool isActive)
    {
        var result = await _mappingService.GetMappingsByStatusAsync(isActive);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region User-based Operations

    [HttpGet("by-user/{userId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByUser(int userId)
    {
        var result = await _mappingService.GetMappingsByUserAsync(userId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-user/{userId}/status/{isActive}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByUserAndStatus(int userId, bool isActive)
    {
        var result = await _mappingService.GetMappingsByUserAndStatusAsync(userId, isActive);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Location-based Operations

    [HttpGet("by-state/{stateId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByState(int stateId)
    {
        var result = await _mappingService.GetMappingsByStateAsync(stateId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-district/{districtId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByDistrict(int districtId)
    {
        var result = await _mappingService.GetMappingsByDistrictAsync(districtId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-block/{blockId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByBlock(int blockId)
    {
        var result = await _mappingService.GetMappingsByBlockAsync(blockId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-gp/{gpId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByGp(int gpId)
    {
        var result = await _mappingService.GetMappingsByGpAsync(gpId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-village/{villageId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByVillage(int villageId)
    {
        var result = await _mappingService.GetMappingsByVillageAsync(villageId);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Center-based Operations

    [HttpGet("by-center/{centerId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByCenter(int centerId)
    {
        var result = await _mappingService.GetMappingsByCenterAsync(centerId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-center/{centerId}/status/{isActive}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByCenterAndStatus(int centerId, bool isActive)
    {
        var result = await _mappingService.GetMappingsByCenterAndStatusAsync(centerId, isActive);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Search and Filter Operations

    [HttpGet("search")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> SearchMappings([FromQuery] string searchTerm)
    {
        var result = await _mappingService.SearchMappingsAsync(searchTerm);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("list")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyListDto>>>> GetMappingsList()
    {
        var result = await _mappingService.GetMappingsListAsync();
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Geographic Hierarchy Operations

    [HttpGet("by-location-hierarchy")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByLocationHierarchy(
        [FromQuery] int? stateId = null,
        [FromQuery] int? districtId = null,
        [FromQuery] int? blockId = null,
        [FromQuery] int? gpId = null,
        [FromQuery] int? villageId = null)
    {
        var result = await _mappingService.GetMappingsByLocationHierarchyAsync(stateId, districtId, blockId, gpId, villageId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-user-location/{userId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>>> GetMappingsByUserAndLocation(
        int userId,
        [FromQuery] int? stateId = null,
        [FromQuery] int? districtId = null,
        [FromQuery] int? blockId = null,
        [FromQuery] int? gpId = null,
        [FromQuery] int? villageId = null)
    {
        var result = await _mappingService.GetMappingsByUserAndLocationAsync(userId, stateId, districtId, blockId, gpId, villageId);
        return StatusCode(result.StatusCode, result);
    }

    #endregion
}
