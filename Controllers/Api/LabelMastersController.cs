using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class LabelMastersController : ControllerBase
{
    private readonly ILabelMasterService _labelMasterService;
    private readonly ILabelService _labelService;
    private readonly ILogger<LabelMastersController> _logger;

    public LabelMastersController(
        ILabelMasterService labelMasterService,
        ILabelService labelService,
        ILogger<LabelMastersController> logger)
    {
        _labelMasterService = labelMasterService;
        _labelService = labelService;
        _logger = logger;
    }

    #region Label Master Operations (Parent Table - TbllabelMaster)

    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TbllabelMasterDto>>>> GetAllLabelMasters()
    {
        var result = await _labelMasterService.GetMastersAsync();
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponseDto<TbllabelMasterDto>>> GetLabelMaster(int id)
    {
        var result = await _labelMasterService.GetMasterByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponseDto<TbllabelMasterDto>>> CreateLabelMaster([FromBody] CreateTbllabelMasterDto createDto)
    {
        var result = await _labelMasterService.CreateMasterAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponseDto<TbllabelMasterDto>>> UpdateLabelMaster(int id, [FromBody] UpdateTbllabelMasterDto updateDto)
    {
        var result = await _labelMasterService.UpdateMasterAsync(id, updateDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteLabelMaster(int id)
    {
        var result = await _labelMasterService.DeleteMasterAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    #endregion

    #region Label Operations (Child Table - Tbllabel)


    [HttpGet("labels")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TbllabelDto>>>> GetAllLabels()
    {
        var result = await _labelService.GetAllAsync();
        return StatusCode(result.StatusCode, result);

    }


    [HttpGet("labels/{id}")]
    public async Task<ActionResult<ApiResponseDto<TbllabelDto>>> GetLabel(int id)
    {
        var result = await _labelService.GetLabelByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }


    [HttpGet("labels/by-master/{masterId}")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<TbllabelDto>>>> GetLabelsByMaster(int masterId)
    {
        var result = await _labelService.GetLabelsByMasterAsync(masterId);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPost("labels")]
    public async Task<ActionResult<ApiResponseDto<TbllabelDto>>> CreateLabel([FromBody] CreateTbllabelDto createDto)
    {
        var result = await _labelService.CreateLabelAsync(createDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpPut("labels/{id}")]
    public async Task<ActionResult<ApiResponseDto<TbllabelDto>>> UpdateLabel(int id, [FromBody] UpdateTbllabelDto updateDto)
    {
        var result = await _labelService.UpdateLabelAsync(id, updateDto);
        return StatusCode(result.StatusCode, result);
    }


    [HttpDelete("labels/{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteLabel(int id)
    {
        var result = await _labelService.DeleteLabelAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    #endregion
}
