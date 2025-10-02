using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FlagValueMlController : ControllerBase
{
    private readonly IFlagValueMlService _flagValueMlService;
    private readonly ILogger<FlagValueMlController> _logger;

    public FlagValueMlController(IFlagValueMlService flagValueMlService, ILogger<FlagValueMlController> logger)
    {
        _flagValueMlService = flagValueMlService;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _flagValueMlService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _flagValueMlService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("paginated")]
    public async Task<IActionResult> GetAllPaginated([FromQuery] PaginationDto pagination)
    {
        var result = await _flagValueMlService.GetAllPaginatedAsync(pagination);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFlagValueMlDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponseDto<object>.ErrorResponse("Invalid model state", 400));
        }

        var result = await _flagValueMlService.CreateAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFlagValueMlDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponseDto<object>.ErrorResponse("Invalid model state", 400));
        }

        var result = await _flagValueMlService.UpdateAsync(id, updateDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _flagValueMlService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("flag-value/{flagValueId}")]
    public async Task<IActionResult> GetByFlagValueId(int flagValueId)
    {
        var result = await _flagValueMlService.GetByFlagValueIdAsync(flagValueId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("flag-value/{flagValueId}/grouped")]
    public async Task<IActionResult> GetTranslationsGrouped(int flagValueId)
    {
        var result = await _flagValueMlService.GetTranslationsGroupedAsync(flagValueId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("language/{LanguageCode}")]
    public async Task<IActionResult> GetByLanguageCode(int LanguageCode)
    {
        var result = await _flagValueMlService.GetByLanguageCodeAsync(LanguageCode);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("language/{LanguageCode}/paginated")]
    public async Task<IActionResult> GetByLanguageCodePaginated(int LanguageCode, [FromQuery] PaginationDto pagination)
    {
        var result = await _flagValueMlService.GetByLanguageCodePaginatedAsync(LanguageCode, pagination);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("language/{LanguageCode}/flags")]
    public async Task<IActionResult> GetLanguageSpecificFlags(int LanguageCode)
    {
        var result = await _flagValueMlService.GetLanguageSpecificFlagsAsync(LanguageCode);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("flag-code/{flagCode}/language/{LanguageCode}")]
    public async Task<IActionResult> GetByFlagCodeAndLanguage(int flagCode, int LanguageCode)
    {
        var result = await _flagValueMlService.GetByFlagCodeAndLanguageAsync(flagCode, LanguageCode);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("flag-code/{flagCode}/language/{LanguageCode}/paginated")]
    public async Task<IActionResult> GetByFlagCodeAndLanguagePaginated(int flagCode, int LanguageCode, [FromQuery] PaginationDto pagination)
    {
        var result = await _flagValueMlService.GetByFlagCodeAndLanguagePaginatedAsync(flagCode, LanguageCode, pagination);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> CreateBulkTranslations([FromBody] BulkTranslationDto bulkDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponseDto<object>.ErrorResponse("Invalid model state", 400));
        }

        var result = await _flagValueMlService.CreateBulkTranslationsAsync(bulkDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("bulk")]
    public async Task<IActionResult> UpdateBulkTranslations([FromBody] BulkTranslationDto bulkDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponseDto<object>.ErrorResponse("Invalid model state", 400));
        }

        var result = await _flagValueMlService.UpdateBulkTranslationsAsync(bulkDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("language/{LanguageCode}")]
    public async Task<IActionResult> DeleteTranslationsByLanguage(int LanguageCode)
    {
        var result = await _flagValueMlService.DeleteTranslationsByLanguageAsync(LanguageCode);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("flag-value/{flagValueId}/all-translations")]
    public async Task<IActionResult> DeleteTranslationsByFlagValue(int flagValueId)
    {
        var result = await _flagValueMlService.DeleteTranslationsByFlagValueAsync(flagValueId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("languages/available")]
    public async Task<IActionResult> GetAvailableLanguages()
    {
        var result = await _flagValueMlService.GetAvailableLanguagesAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("language/{LanguageCode}/missing")]
    public async Task<IActionResult> GetMissingTranslations(int LanguageCode)
    {
        var result = await _flagValueMlService.GetMissingTranslationsAsync(LanguageCode);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("validate/flag-value/{flagValueId}/language/{LanguageCode}")]
    public async Task<IActionResult> ValidateTranslation(int flagValueId, int LanguageCode)
    {
        var result = await _flagValueMlService.ValidateTranslationAsync(flagValueId, LanguageCode);
        return StatusCode(result.StatusCode, result);
    }
}
