using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]

public class MstFlagController : ControllerBase
{
    private readonly IMstFlagService _mstFlagService;
    private readonly IFlagValueService _flagValueService;
    private readonly ILogger<MstFlagController> _logger;

    public MstFlagController(
        IMstFlagService mstFlagService,
        IFlagValueService flagValueService,
        ILogger<MstFlagController> logger)
    {
        _mstFlagService = mstFlagService;
        _flagValueService = flagValueService;
        _logger = logger;
    }

    #region MstFlag CRUD Operations

    /// <summary>
    /// Get all flags
    /// </summary>
    /// <returns>List of all flags</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstFlagDto>>>> GetAllFlags()
    {
        var result = await _mstFlagService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get all flags with pagination
    /// </summary>
    /// <param name="pagination">Pagination parameters</param>
    /// <returns>Paginated list of flags</returns>
    [HttpGet("paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<MstFlagDto>>>> GetAllFlagsPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _mstFlagService.GetAllPaginatedAsync(pagination);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get flag by ID
    /// </summary>
    /// <param name="id">Flag ID</param>
    /// <returns>Flag details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<MstFlagDto>>> GetFlag(int id)
    {
        var result = await _mstFlagService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Create a new flag
    /// </summary>
    /// <param name="createDto">Flag creation data</param>
    /// <returns>Created flag</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<MstFlagDto>>> CreateFlag([FromBody] CreateMstFlagDto createDto)
    {
        var result = await _mstFlagService.CreateAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Update an existing flag
    /// </summary>
    /// <param name="id">Flag ID</param>
    /// <param name="updateDto">Flag update data</param>
    /// <returns>Updated flag</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<MstFlagDto>>> UpdateFlag(int id, [FromBody] UpdateMstFlagDto updateDto)
    {
        var result = await _mstFlagService.UpdateAsync(id, updateDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Delete a flag
    /// </summary>
    /// <param name="id">Flag ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteFlag(int id)
    {
        var result = await _mstFlagService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Flag Status Operations

    /// <summary>
    /// Get active flags only
    /// </summary>
    /// <returns>List of active flags</returns>
    [HttpGet("active")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstFlagDto>>>> GetActiveFlags()
    {
        var result = await _mstFlagService.GetActiveFlagsAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get inactive flags only
    /// </summary>
    /// <returns>List of inactive flags</returns>
    [HttpGet("inactive")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstFlagDto>>>> GetInactiveFlags()
    {
        var result = await _mstFlagService.GetInactiveFlagsAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Search flags by name or description
    /// </summary>
    /// <param name="searchTerm">Search term</param>
    /// <returns>Matching flags</returns>
    [HttpGet("search")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstFlagDto>>>> SearchFlags([FromQuery] string searchTerm)
    {
        var result = await _mstFlagService.SearchFlagsAsync(searchTerm);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Flag with Values Operations

    /// <summary>
    /// Get flag with all its values
    /// </summary>
    /// <param name="flagId">Flag ID</param>
    /// <returns>Flag with its values</returns>
    [HttpGet("{flagId}/with-values")]
    public async Task<ActionResult<ApiResponseDto<MstFlagWithValuesDto>>> GetFlagWithValues(int flagId)
    {
        var result = await _mstFlagService.GetFlagWithValuesAsync(flagId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get all flags with their values
    /// </summary>
    /// <returns>All flags with their values</returns>
    [HttpGet("with-values")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>>> GetAllFlagsWithValues()
    {
        var result = await _mstFlagService.GetAllFlagsWithValuesAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get all flags with their values (paginated)
    /// </summary>
    /// <param name="pagination">Pagination parameters</param>
    /// <returns>Paginated flags with values</returns>
    [HttpGet("with-values/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>>> GetAllFlagsWithValuesPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _mstFlagService.GetAllFlagsWithValuesPaginatedAsync(pagination);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Create a new flag with multiple values
    /// </summary>
    /// <param name="createDto">Flag with values creation data</param>
    /// <returns>Created flag with values</returns>
    [HttpPost("with-values")]
    public async Task<ActionResult<ApiResponseDto<MstFlagWithValuesDto>>> CreateFlagWithValues([FromBody] CreateMstFlagWithValuesDto createDto)
    {
        var result = await _mstFlagService.CreateFlagWithValuesAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Update a flag with its values
    /// </summary>
    /// <param name="flagId">Flag ID</param>
    /// <param name="updateDto">Flag with values update data</param>
    /// <returns>Updated flag with values</returns>
    [HttpPut("{flagId}/with-values")]
    public async Task<ActionResult<ApiResponseDto<MstFlagWithValuesDto>>> UpdateFlagWithValues(int flagId, [FromBody] UpdateMstFlagWithValuesDto updateDto)
    {
        var result = await _mstFlagService.UpdateFlagWithValuesAsync(flagId, updateDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Delete a flag and all its values
    /// </summary>
    /// <param name="flagId">Flag ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{flagId}/with-values")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteFlagWithValues(int flagId)
    {
        var result = await _mstFlagService.DeleteFlagWithValuesAsync(flagId);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region FlagValue CRUD Operations

    /// <summary>
    /// Get all flag values
    /// </summary>
    /// <returns>List of all flag values</returns>
    [HttpGet("values")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> GetAllFlagValues()
    {
        var result = await _flagValueService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get flag values by flag ID
    /// </summary>
    /// <param name="flagId">Flag ID</param>
    /// <returns>List of flag values for the specified flag</returns>
    [HttpGet("{flagId}/values")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> GetFlagValuesByFlagId(int flagId)
    {
        var result = await _flagValueService.GetByFlagIdAsync(flagId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get flag value by ID
    /// </summary>
    /// <param name="valueId">Flag value ID</param>
    /// <returns>Flag value details</returns>
    [HttpGet("values/{valueId}")]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> GetFlagValue(int valueId)
    {
        var result = await _flagValueService.GetByIdAsync(valueId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Create a new flag value
    /// </summary>
    /// <param name="createDto">Flag value creation data</param>
    /// <returns>Created flag value</returns>
    [HttpPost("values")]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> CreateFlagValue([FromBody] CreateFlagValueDto createDto)
    {
        var result = await _flagValueService.CreateAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Update an existing flag value
    /// </summary>
    /// <param name="valueId">Flag value ID</param>
    /// <param name="updateDto">Flag value update data</param>
    /// <returns>Updated flag value</returns>
    [HttpPut("values/{valueId}")]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> UpdateFlagValue(int valueId, [FromBody] UpdateFlagValueDto updateDto)
    {
        var result = await _flagValueService.UpdateAsync(valueId, updateDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Delete a flag value
    /// </summary>
    /// <param name="valueId">Flag value ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("values/{valueId}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteFlagValue(int valueId)
    {
        var result = await _flagValueService.DeleteAsync(valueId);
        return StatusCode(result.StatusCode, result);
    }

    #endregion
}
