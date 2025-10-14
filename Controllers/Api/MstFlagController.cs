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

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstFlagDto>>>> GetAllFlags()
    {
        var result = await _mstFlagService.GetFlagsAsync();
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<MstFlagDto>>>> GetAllFlagsPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _mstFlagService.GetFlagsPaginatedAsync(pagination);
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<MstFlagDto>>> GetFlag(int id)
    {
        var result = await _mstFlagService.GetFlagByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<MstFlagDto>>> CreateFlag([FromBody] CreateMstFlagDto createDto)
    {
        var result = await _mstFlagService.CreateFlagAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<MstFlagDto>>> UpdateFlag(int id, [FromBody] UpdateMstFlagDto updateDto)
    {
        var result = await _mstFlagService.UpdateFlagAsync(id, updateDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteFlag(int id)
    {
        var result = await _mstFlagService.DeleteFlagAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Flag Status Operations (Not Implemented in Simplified Service)


    [HttpGet("active")]
    public ActionResult<ApiResponseDto<IEnumerable<MstFlagDto>>> GetActiveFlags()
    {
        return StatusCode(501, ApiResponseDto<IEnumerable<MstFlagDto>>.ErrorResponse("Get active flags not implemented in simplified service", 501));
    }


    [HttpGet("inactive")]
    public ActionResult<ApiResponseDto<IEnumerable<MstFlagDto>>> GetInactiveFlags()
    {
        return StatusCode(501, ApiResponseDto<IEnumerable<MstFlagDto>>.ErrorResponse("Get inactive flags not implemented in simplified service", 501));
    }


    [HttpGet("search")]
    public ActionResult<ApiResponseDto<IEnumerable<MstFlagDto>>> SearchFlags([FromQuery] string searchTerm)
    {
        return StatusCode(501, ApiResponseDto<IEnumerable<MstFlagDto>>.ErrorResponse("Search flags not implemented in simplified service", 501));
    }

    #endregion

    #region Flag with Values Operations


    [HttpGet("{flagId}/with-values")]
    public async Task<ActionResult<ApiResponseDto<MstFlagWithValuesDto>>> GetFlagWithValues(int flagId)
    {
        var result = await _mstFlagService.GetFlagWithValuesByIdAsync(flagId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("by-name/{flagName}/with-values")]
    public async Task<ActionResult<ApiResponseDto<MstFlagWithValuesDto>>> GetFlagWithValuesByName(string flagName)
    {
        var result = await _mstFlagService.GetFlagWithValuesByNameAsync(flagName);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("with-values")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>>> GetAllFlagsWithValues()
    {
        var result = await _mstFlagService.GetAllFlagsWithValuesAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("with-values/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>>> GetAllFlagsWithValuesPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _mstFlagService.GetAllFlagsWithValuesPaginatedAsync(pagination);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPost("with-values")]
    public ActionResult<ApiResponseDto<MstFlagWithValuesDto>> CreateFlagWithValues([FromBody] CreateMstFlagWithValuesDto createDto)
    {
        return StatusCode(501, ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Create flag with values not implemented in simplified service", 501));
    }


    [HttpPut("{flagId}/with-values")]
    public ActionResult<ApiResponseDto<MstFlagWithValuesDto>> UpdateFlagWithValues(int flagId, [FromBody] UpdateMstFlagWithValuesDto updateDto)
    {
        return StatusCode(501, ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Update flag with values not implemented in simplified service", 501));
    }


    [HttpDelete("{flagId}/with-values")]
    public ActionResult<ApiResponseDto<bool>> DeleteFlagWithValues(int flagId)
    {
        return StatusCode(501, ApiResponseDto<bool>.ErrorResponse("Delete flag with values not implemented in simplified service", 501));
    }

    #endregion

    #region FlagValue CRUD Operations


    [HttpGet("values")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> GetAllFlagValues()
    {
        var result = await _flagValueService.GetAllFlagValuesAsync();
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("values/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>>> GetAllFlagValuesPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _flagValueService.GetAllFlagValuesPaginatedAsync(pagination);
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("{flagId}/values")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> GetFlagValuesByFlagId(int flagId)
    {
        var result = await _flagValueService.GetFlagValuesByFlagIdAsync(flagId);
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("{flagId}/values/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>>> GetFlagValuesByFlagIdPaginated(int flagId, [FromQuery] PaginationDto pagination)
    {
        var result = await _flagValueService.GetFlagValuesByFlagIdPaginatedAsync(flagId, pagination);
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("values/{valueId}")]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> GetFlagValue(int valueId)
    {
        var result = await _flagValueService.GetFlagValueByIdAsync(valueId);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPost("values")]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> CreateFlagValue([FromBody] CreateFlagValueDto createDto)
    {
        var result = await _flagValueService.CreateFlagValueAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPut("values/{valueId}")]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> UpdateFlagValue(int valueId, [FromBody] UpdateFlagValueDto updateDto)
    {
        var result = await _flagValueService.UpdateFlagValueAsync(valueId, updateDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpDelete("values/{valueId}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteFlagValue(int valueId)
    {
        var result = await _flagValueService.DeleteFlagValueAsync(valueId);
        return StatusCode(result.StatusCode, result);
    }

    #endregion
}
