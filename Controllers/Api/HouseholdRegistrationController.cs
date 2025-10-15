using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class HouseholdRegistrationController : ControllerBase
{
    private readonly IHouseholdRegistrationService _householdRegistrationService;
    private readonly ILogger<HouseholdRegistrationController> _logger;

    public HouseholdRegistrationController(
        IHouseholdRegistrationService householdRegistrationService,
        ILogger<HouseholdRegistrationController> logger)
    {
        _householdRegistrationService = householdRegistrationService;
        _logger = logger;
    }

    #region CRUD Operations

    /// <summary>
    /// Get all household registrations with optional basic filters
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>>> GetAllHouseholdRegistrations(
        [FromQuery] int? stateId = null,
        [FromQuery] int? districtId = null,
        [FromQuery] int? blockId = null,
        [FromQuery] int? village = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int? limit = null)
    {
        if (stateId.HasValue || districtId.HasValue || blockId.HasValue || village.HasValue || isActive.HasValue || limit.HasValue)
        {
            // Use search endpoint for filtered results
            var searchDto = new HouseholdRegistrationSearchDto
            {
                StateId = stateId,
                DistrictId = districtId,
                BlockId = blockId,
                Village = village,
                IsActive = isActive,
                PageNumber = 1,
                PageSize = limit ?? 100,
                SortBy = "HouseholdId",
                SortDirection = "desc"
            };

            var result = await _householdRegistrationService.SearchAsync(searchDto);
            return StatusCode(result.StatusCode, result);
        }
        else
        {
            // Get all without filters
            var result = await _householdRegistrationService.GetAllAsync();
            return StatusCode(result.StatusCode, result);
        }
    }

    /// <summary>
    /// Get household registration by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<HouseholdRegistrationDto>>> GetHouseholdRegistration(int id)
    {
        var result = await _householdRegistrationService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Create new household registration
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<HouseholdRegistrationDto>>> CreateHouseholdRegistration([FromBody] CreateHouseholdRegistrationDto createDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
            return BadRequest(ApiResponseDto<HouseholdRegistrationDto>.ErrorResponse("Validation failed", 400, errors));
        }

        var result = await _householdRegistrationService.CreateAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Update household registration
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<HouseholdRegistrationDto>>> UpdateHouseholdRegistration(int id, [FromBody] UpdateHouseholdRegistrationDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
            return BadRequest(ApiResponseDto<HouseholdRegistrationDto>.ErrorResponse("Validation failed", 400, errors));
        }

        var result = await _householdRegistrationService.UpdateAsync(id, updateDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Delete household registration (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteHouseholdRegistration(int id)
    {
        var result = await _householdRegistrationService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Search and Pagination

    /// <summary>
    /// Get paginated household registrations with search and filters
    /// </summary>
    [HttpGet("paginated")]
    public async Task<ActionResult<ApiResponseDto<object>>> GetPaginatedHouseholdRegistrations(
        [FromQuery] string? searchTerm = null,
        [FromQuery] int? stateId = null,
        [FromQuery] int? districtId = null,
        [FromQuery] int? blockId = null,
        [FromQuery] int? village = null,
        [FromQuery] int? religion = null,
        [FromQuery] int? socialCategory = null,
        [FromQuery] int? isMigrantWorker = null,
        [FromQuery] DateOnly? visitDateFrom = null,
        [FromQuery] DateOnly? visitDateTo = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sortBy = "HouseholdId",
        [FromQuery] string? sortDirection = "desc")
    {
        var searchDto = new HouseholdRegistrationSearchDto
        {
            SearchTerm = searchTerm,
            StateId = stateId,
            DistrictId = districtId,
            BlockId = blockId,
            Village = village,
            Religion = religion,
            SocialCategory = socialCategory,
            IsMigrantWorker = isMigrantWorker,
            VisitDateFrom = visitDateFrom,
            VisitDateTo = visitDateTo,
            IsActive = isActive,
            PageNumber = pageNumber,
            PageSize = pageSize,
            SortBy = sortBy,
            SortDirection = sortDirection
        };

        var result = await _householdRegistrationService.GetPaginatedAsync(searchDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Search household registrations with filters
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>>> SearchHouseholdRegistrations(
        [FromQuery] string? searchTerm = null,
        [FromQuery] int? stateId = null,
        [FromQuery] int? districtId = null,
        [FromQuery] int? blockId = null,
        [FromQuery] int? village = null,
        [FromQuery] int? religion = null,
        [FromQuery] int? socialCategory = null,
        [FromQuery] int? isMigrantWorker = null,
        [FromQuery] DateOnly? visitDateFrom = null,
        [FromQuery] DateOnly? visitDateTo = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = "HouseholdId",
        [FromQuery] string? sortDirection = "desc")
    {
        var searchDto = new HouseholdRegistrationSearchDto
        {
            SearchTerm = searchTerm,
            StateId = stateId,
            DistrictId = districtId,
            BlockId = blockId,
            Village = village,
            Religion = religion,
            SocialCategory = socialCategory,
            IsMigrantWorker = isMigrantWorker,
            VisitDateFrom = visitDateFrom,
            VisitDateTo = visitDateTo,
            IsActive = isActive,
            PageNumber = 1,
            PageSize = int.MaxValue, // Get all results for search
            SortBy = sortBy,
            SortDirection = sortDirection
        };

        var result = await _householdRegistrationService.SearchAsync(searchDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get household registrations by state
    /// </summary>
    [HttpGet("by-state/{stateId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>>> GetHouseholdRegistrationsByState(int stateId)
    {
        var searchDto = new HouseholdRegistrationSearchDto { StateId = stateId };
        var result = await _householdRegistrationService.SearchAsync(searchDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get household registrations by district
    /// </summary>
    [HttpGet("by-district/{districtId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>>> GetHouseholdRegistrationsByDistrict(int districtId)
    {
        var searchDto = new HouseholdRegistrationSearchDto { DistrictId = districtId };
        var result = await _householdRegistrationService.SearchAsync(searchDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get household registrations by village
    /// </summary>
    [HttpGet("by-village/{villageId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>>> GetHouseholdRegistrationsByVillage(int villageId)
    {
        var searchDto = new HouseholdRegistrationSearchDto { Village = villageId };
        var result = await _householdRegistrationService.SearchAsync(searchDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get household registrations by migrant worker status
    /// </summary>
    [HttpGet("migrant-workers/{isMigrantWorker}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>>> GetMigrantWorkerHouseholds(int isMigrantWorker)
    {
        var searchDto = new HouseholdRegistrationSearchDto { IsMigrantWorker = isMigrantWorker };
        var result = await _householdRegistrationService.SearchAsync(searchDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get household registrations by visit date range
    /// </summary>
    [HttpGet("by-date-range")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>>> GetHouseholdRegistrationsByDateRange(
        [FromQuery] DateOnly? fromDate, 
        [FromQuery] DateOnly? toDate)
    {
        var searchDto = new HouseholdRegistrationSearchDto 
        { 
            VisitDateFrom = fromDate, 
            VisitDateTo = toDate 
        };
        var result = await _householdRegistrationService.SearchAsync(searchDto);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Statistics and Reports

    /// <summary>
    /// Get household registration statistics
    /// </summary>
    [HttpGet("statistics")]
    public async Task<ActionResult<ApiResponseDto<object>>> GetHouseholdRegistrationStatistics()
    {
        try
        {
            var allHouseholds = await _householdRegistrationService.GetAllAsync();
            if (!allHouseholds.Success || allHouseholds.Data == null)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResponse("Failed to retrieve household data"));
            }

            var households = allHouseholds.Data.ToList();

            var statistics = new
            {
                TotalHouseholds = households.Count,
                TotalAdults = households.Sum(h => h.AdultsAbove18 ?? 0),
                TotalChildrenUnder3 = households.Sum(h => h.ChildrenUnder3 ?? 0),
                TotalChildren3to6 = households.Sum(h => h.Children3to6 ?? 0),
                TotalChildren6to18 = households.Sum(h => h.Children6to18 ?? 0),
                TotalPregnantWomen = households.Sum(h => h.PregnantWomen ?? 0),
                MigrantWorkerHouseholds = households.Count(h => h.IsMigrantWorker == 1),
                NonMigrantWorkerHouseholds = households.Count(h => h.IsMigrantWorker == 0),
                ByState = households.GroupBy(h => h.StateId)
                    .Select(g => new { StateId = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count),
                ByReligion = households.GroupBy(h => h.Religion)
                    .Select(g => new { Religion = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count),
                BySocialCategory = households.GroupBy(h => h.SocialCategory)
                    .Select(g => new { SocialCategory = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
            };

            return Ok(ApiResponseDto<object>.SuccessResponse(statistics));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting household registration statistics");
            return StatusCode(500, ApiResponseDto<object>.ErrorResponse("Failed to retrieve statistics"));
        }
    }

    #endregion
}
