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



    [HttpGet("values/grouped")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<object>>>> GetGroupedFlagValues([FromQuery] PaginationDto pagination)
    {
        var valuesResult = await _flagValueService.GetAllFlagValuesAsync();
        if (!valuesResult.Success || valuesResult.Data == null)
        {
            return StatusCode(valuesResult.StatusCode, ApiResponseDto<PaginatedResponseDto<object>>.ErrorResponse(valuesResult.Message, valuesResult.StatusCode, valuesResult.Errors));
        }

        // Group all values by ValueId and include common fields once
        var grouped = valuesResult.Data
            .GroupBy(v => new { v.ValueId, v.FlagId })
            .Select(g =>
            {
                var first = g.First();
                return new
                {
                    ValueId = g.Key.ValueId,
                    FlagId = g.Key.FlagId,
                    FlagName = first.FlagName,
                    IsDeleted = first.IsDeleted ?? false,
                    Sequence = first.Sequence,
                    Icon = first.Icon,
                    Translations = g.Select(x => new { Languageid = x.Languageid, Value = x.Value }).ToList(),
                    CreatedAt = first.CreatedAt,
                    UpdatedAt = first.UpdatedAt,
                    CreatedBy = first.CreatedBy,
                    UpdatedBy = first.UpdatedBy
                } as object;
            })
            .ToList();

        // Apply pagination to grouped results
        var totalRecords = grouped.Count;
        var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);
        var paginatedData = grouped
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToList();

        var paginatedResponse = new PaginatedResponseDto<object>
        {
            Data = paginatedData,
            TotalRecords = totalRecords,
            CurrentPage = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalPages = totalPages,
            HasNextPage = pagination.PageNumber < totalPages,
            HasPreviousPage = pagination.PageNumber > 1
        };

        return StatusCode(200, ApiResponseDto<PaginatedResponseDto<object>>.SuccessResponse(paginatedResponse));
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
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<object>>>> GetAllFlagsWithValuesPaginated([FromQuery] PaginationDto pagination)
    {
        var valuesResult = await _flagValueService.GetAllFlagValuesAsync();
        if (!valuesResult.Success || valuesResult.Data == null)
        {
            return StatusCode(valuesResult.StatusCode, ApiResponseDto<PaginatedResponseDto<object>>.ErrorResponse(valuesResult.Message, valuesResult.StatusCode, valuesResult.Errors));
        }

        var grouped = valuesResult.Data
            .GroupBy(v => v.ValueId)
            .Select(g =>
            {
                var first = g.First();
                return new
                {
                    ValueId = g.Key,
                    FlagId = first.FlagId,
                    FlagName = first.FlagName,
                    IsDeleted = first.IsDeleted ?? false,
                    Sequence = first.Sequence,
                    Icon = first.Icon,
                    Translations = g.Select(x => new { Languageid = x.Languageid, Value = x.Value }).ToList(),
                    CreatedAt = first.CreatedAt,
                    UpdatedAt = first.UpdatedAt,
                    CreatedBy = first.CreatedBy,
                    UpdatedBy = first.UpdatedBy
                } as object;
            })
            .ToList();

        var totalRecords = grouped.Count;
        var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);
        var paginatedData = grouped
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToList();

        var paginatedResponse = new PaginatedResponseDto<object>
        {
            Data = paginatedData,
            TotalRecords = totalRecords,
            CurrentPage = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalPages = totalPages,
            HasNextPage = pagination.PageNumber < totalPages,
            HasPreviousPage = pagination.PageNumber > 1
        };

        return StatusCode(200, ApiResponseDto<PaginatedResponseDto<object>>.SuccessResponse(paginatedResponse));
    }


    [HttpPost("with-values")]
    public async Task<ActionResult<ApiResponseDto<MstFlagWithValuesDto>>> CreateFlagWithValues([FromBody] CreateMstFlagWithValuesDto createDto)
    {
        var result = await _mstFlagService.CreateFlagWithValuesAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPut("{flagId}/with-values")]
    public async Task<ActionResult<ApiResponseDto<MstFlagWithValuesDto>>> UpdateFlagWithValues(int flagId, [FromBody] UpdateMstFlagWithValuesDto updateDto)
    {
        var result = await _mstFlagService.UpdateFlagWithValuesAsync(flagId, updateDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpDelete("{flagId}/with-values")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteFlagWithValues(int flagId)
    {
        var result = await _mstFlagService.DeleteFlagWithValuesAsync(flagId);
        return StatusCode(result.StatusCode, result);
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
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<object>>>> GetAllFlagValuesPaginated([FromQuery] PaginationDto pagination)
    {
        var valuesResult = await _flagValueService.GetAllFlagValuesAsync();
        if (!valuesResult.Success || valuesResult.Data == null)
        {
            return StatusCode(valuesResult.StatusCode, ApiResponseDto<PaginatedResponseDto<object>>.ErrorResponse(valuesResult.Message, valuesResult.StatusCode, valuesResult.Errors));
        }

        // Group all flag values by ValueId and FlagId and combine languages under Translations
        var grouped = valuesResult.Data
            .GroupBy(v => new { v.ValueId, v.FlagId })
            .Select(g => new
            {
                ValueId = g.Key.ValueId,
                FlagId = g.Key.FlagId,
                FlagName = g.First().FlagName,
                IsDeleted = g.First().IsDeleted ?? false,
                Sequence = g.First().Sequence,
                Icon = g.First().Icon,
                Translations = g.Select(x => new { Id = x.Id, Languageid = x.Languageid, Value = x.Value }).ToList()
            } as object)
            .ToList();

        // Apply pagination over grouped results
        var totalRecords = grouped.Count;
        var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);
        var paginatedData = grouped
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToList();

        var paginatedResponse = new PaginatedResponseDto<object>
        {
            Data = paginatedData,
            TotalRecords = totalRecords,
            CurrentPage = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalPages = totalPages,
            HasNextPage = pagination.PageNumber < totalPages,
            HasPreviousPage = pagination.PageNumber > 1
        };

        return StatusCode(200, ApiResponseDto<PaginatedResponseDto<object>>.SuccessResponse(paginatedResponse));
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


    [HttpPost("values/bulk")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> CreateFlagValuesBulk([FromBody] System.Text.Json.JsonElement body)
    {
        var jsonOptions = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        List<CreateFlagValueDto> items;
        if (body.ValueKind == System.Text.Json.JsonValueKind.Array)
        {
            items = System.Text.Json.JsonSerializer.Deserialize<List<CreateFlagValueDto>>(body.GetRawText(), jsonOptions) ?? new List<CreateFlagValueDto>();
        }
        else
        {
            var single = System.Text.Json.JsonSerializer.Deserialize<CreateFlagValueDto>(body.GetRawText(), jsonOptions);
            items = single != null ? new List<CreateFlagValueDto> { single } : new List<CreateFlagValueDto>();
        }

        var result = await _flagValueService.CreateFlagValuesBulkAsync(items);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPut("values/{Id}")]
    public async Task<ActionResult<ApiResponseDto<FlagValueDto>>> UpdateFlagValue(int Id, [FromBody] UpdateFlagValueDto updateDto)
    {
        var result = await _flagValueService.UpdateFlagValueAsync(Id, updateDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPut("values/bulk-upsert")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<FlagValueDto>>>> UpsertFlagValuesBulk([FromBody] System.Text.Json.JsonElement body)
    {
        var jsonOptions = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        List<CreateFlagValueDto> items;
        if (body.ValueKind == System.Text.Json.JsonValueKind.Array)
        {
            items = System.Text.Json.JsonSerializer.Deserialize<List<CreateFlagValueDto>>(body.GetRawText(), jsonOptions) ?? new List<CreateFlagValueDto>();
        }
        else
        {
            var single = System.Text.Json.JsonSerializer.Deserialize<CreateFlagValueDto>(body.GetRawText(), jsonOptions);
            items = single != null ? new List<CreateFlagValueDto> { single } : new List<CreateFlagValueDto>();
        }

        var result = await _flagValueService.UpsertFlagValuesBulkAsync(items);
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
