using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FlagValuesController : ControllerBase
{
    private readonly IFlagValueService _flagValueService;
    private readonly ILogger<FlagValuesController> _logger;

    public FlagValuesController(IFlagValueService flagValueService, ILogger<FlagValuesController> logger)
    {
        _flagValueService = flagValueService;
        _logger = logger;
    }

    /// <summary>
    /// Get all flag values
    /// </summary>
    /// <returns>List of flag values</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> GetFlagValues()
    {
        var result = await _flagValueService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get all flag values with pagination
    /// </summary>
    /// <param name="pagination">Pagination parameters</param>
    /// <returns>Paginated list of flag values</returns>
    [HttpGet("paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>>> GetFlagValuesPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _flagValueService.GetAllPaginatedAsync(pagination);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get flag value by ID
    /// </summary>
    /// <param name="id">Flag value ID</param>
    /// <returns>Flag value details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> GetFlagValue(int id)
    {
        var result = await _flagValueService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get flag values by flag code
    /// </summary>
    /// <param name="flagCode">Flag code</param>
    /// <returns>List of flag values for the specified flag</returns>
    [HttpGet("by-flag/{flagCode}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> GetFlagValuesByCode(int flagCode)
    {
        var result = await _flagValueService.GetByFlagCodeAsync(flagCode);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get flag values by flag code with pagination
    /// </summary>
    /// <param name="flagCode">Flag code</param>
    /// <param name="pagination">Pagination parameters</param>
    /// <returns>Paginated list of flag values for the specified flag</returns>
    [HttpGet("by-flag/{flagCode}/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>>> GetFlagValuesByCodePaginated(int flagCode, [FromQuery] PaginationDto pagination)
    {
        var result = await _flagValueService.GetByFlagCodePaginatedAsync(flagCode, pagination);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get flag with all its values
    /// </summary>
    /// <param name="flagCode">Flag code</param>
    /// <returns>Flag with its values</returns>
    [HttpGet("flag-with-values/{flagCode}")]
    public async Task<ActionResult<ApiResponseDto<FlagValueListDto>>> GetFlagWithValues(int flagCode)
    {
        var result = await _flagValueService.GetFlagWithValuesAsync(flagCode);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get all flags with their values
    /// </summary>
    /// <returns>All flags with their values</returns>
    [HttpGet("all-flags-with-values")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueListDto>>>> GetAllFlagsWithValues()
    {
        var result = await _flagValueService.GetAllFlagsWithValuesAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get active (non-deleted) flag values
    /// </summary>
    /// <returns>List of active flag values</returns>
    [HttpGet("active")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> GetActiveValues()
    {
        var result = await _flagValueService.GetActiveValuesAsync();
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get active flag values by flag code
    /// </summary>
    /// <param name="flagCode">Flag code</param>
    /// <returns>List of active flag values for the specified flag</returns>
    [HttpGet("active/by-flag/{flagCode}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> GetActiveValuesByFlag(int flagCode)
    {
        var result = await _flagValueService.GetActiveValuesByFlagCodeAsync(flagCode);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Create a new flag value
    /// </summary>
    /// <param name="createDto">Flag value creation data</param>
    /// <returns>Created flag value</returns>
    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> CreateFlagValue([FromBody] CreateFlagValueDto createDto)
    {
        var result = await _flagValueService.CreateAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Update an existing flag value
    /// </summary>
    /// <param name="id">Flag value ID</param>
    /// <param name="updateDto">Flag value update data</param>
    /// <returns>Updated flag value</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> UpdateFlagValue(int id, [FromBody] UpdateFlagValueDto updateDto)
    {
        var result = await _flagValueService.UpdateAsync(id, updateDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Update sequence of a flag value
    /// </summary>
    /// <param name="id">Flag value ID</param>
    /// <param name="sequence">New sequence number</param>
    /// <returns>Success status</returns>
    [HttpPut("{id}/sequence/{sequence}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> UpdateSequence(int id, int sequence)
    {
        var result = await _flagValueService.UpdateSequenceAsync(id, sequence);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Reorder flag values for a specific flag
    /// </summary>
    /// <param name="flagCode">Flag code</param>
    /// <param name="orderedIds">Array of flag value IDs in the desired order</param>
    /// <returns>Success status</returns>
    [HttpPut("reorder/{flagCode}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> ReorderValues(int flagCode, [FromBody] List<int> orderedIds)
    {
        var result = await _flagValueService.ReorderValuesAsync(flagCode, orderedIds);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Delete a flag value (soft delete)
    /// </summary>
    /// <param name="id">Flag value ID</param>
    /// <returns>Success status</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteFlagValue(int id)
    {
        var result = await _flagValueService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }
}
