using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class PartnerController : ControllerBase
{
    private readonly IPartnerService _partnerService;

    public PartnerController(IPartnerService partnerService)
    {
        _partnerService = partnerService;
    }

    [HttpGet("ActiveCentres")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<PartnerDto>>>> GetCentreStatusOne()
    {
        var result = await _partnerService.GetCentreStatusOneAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<PartnerDto>>>> GetAllPaginated(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? patnerType = null,
        [FromQuery] string? isActive = null,
        [FromQuery] string? search = null,
        [FromQuery] DateTime? createdFrom = null,
        [FromQuery] DateTime? createdTo = null)
    {
        var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
        var result = await _partnerService.GetAllAsync(pagination, patnerType, isActive, search, createdFrom, createdTo);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<PartnerDto>>>> GetAll()
    {
        var result = await _partnerService.GetAllAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<PartnerDto>>> GetById(int id)
    {
        var result = await _partnerService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<PartnerDto>>> Create([FromBody] CreatePartnerDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _partnerService.CreateAsync(dto);
        if (!result.Success)
            return StatusCode(result.StatusCode, result);

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.PatnerId }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<PartnerDto>>> Update(int id, [FromBody] UpdatePartnerDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _partnerService.UpdateAsync(id, dto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> Delete(int id)
    {
        var result = await _partnerService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }
}


