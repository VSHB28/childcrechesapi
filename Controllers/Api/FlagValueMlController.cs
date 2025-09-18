using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChildApp_BRD.Controllers.Api;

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

    [HttpGet("language/{languageCode}")]
    public async Task<IActionResult> GetByLanguageCode(int languageCode)
    {
        var result = await _flagValueMlService.GetByLanguageCodeAsync(languageCode);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("language/{languageCode}/paginated")]
    public async Task<IActionResult> GetByLanguageCodePaginated(int languageCode, [FromQuery] PaginationDto pagination)
    {
        var result = await _flagValueMlService.GetByLanguageCodePaginatedAsync(languageCode, pagination);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("language/{languageCode}/flags")]
    public async Task<IActionResult> GetLanguageSpecificFlags(int languageCode)
    {
        var result = await _flagValueMlService.GetLanguageSpecificFlagsAsync(languageCode);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("flag-code/{flagCode}/language/{languageCode}")]
    public async Task<IActionResult> GetByFlagCodeAndLanguage(int flagCode, int languageCode)
    {
        var result = await _flagValueMlService.GetByFlagCodeAndLanguageAsync(flagCode, languageCode);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("flag-code/{flagCode}/language/{languageCode}/paginated")]
    public async Task<IActionResult> GetByFlagCodeAndLanguagePaginated(int flagCode, int languageCode, [FromQuery] PaginationDto pagination)
    {
        var result = await _flagValueMlService.GetByFlagCodeAndLanguagePaginatedAsync(flagCode, languageCode, pagination);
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

    [HttpDelete("language/{languageCode}")]
    public async Task<IActionResult> DeleteTranslationsByLanguage(int languageCode)
    {
        var result = await _flagValueMlService.DeleteTranslationsByLanguageAsync(languageCode);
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

    [HttpGet("language/{languageCode}/missing")]
    public async Task<IActionResult> GetMissingTranslations(int languageCode)
    {
        var result = await _flagValueMlService.GetMissingTranslationsAsync(languageCode);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("validate/flag-value/{flagValueId}/language/{languageCode}")]
    public async Task<IActionResult> ValidateTranslation(int flagValueId, int languageCode)
    {
        var result = await _flagValueMlService.ValidateTranslationAsync(flagValueId, languageCode);
        return StatusCode(result.StatusCode, result);
    }
}