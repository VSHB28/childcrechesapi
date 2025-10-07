using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ChildCreches.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class TbllabelMastersController : ControllerBase
{
    private readonly ITbllabelService _service;

    public TbllabelMastersController(ITbllabelService service)
    {
        _service = service;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var res = await _service.GetMastersAsync();
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var res = await _service.GetMasterByIdAsync(id);
        return StatusCode(res.StatusCode, res);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTbllabelMasterDto createDto)
    {
        var res = await _service.CreateMasterAsync(createDto);
        return StatusCode(res.StatusCode, res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTbllabelMasterDto updateDto)
    {
        var res = await _service.UpdateMasterAsync(id, updateDto);
        return StatusCode(res.StatusCode, res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _service.DeleteMasterAsync(id);
        return StatusCode(res.StatusCode, res);
    }

    // Label endpoints consolidated in the same controller

    [HttpGet("labels/by-master/{masterId:int}")]
    public async Task<IActionResult> GetLabelsByMaster(int masterId)
    {
        var res = await _service.GetLabelsByMasterAsync(masterId);
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("labels/{id:int}")]
    public async Task<IActionResult> GetLabelById(int id)
    {
        var res = await _service.GetLabelByIdAsync(id);
        return StatusCode(res.StatusCode, res);
    }

    [HttpPost("labels")]
    public async Task<IActionResult> CreateLabel([FromBody] CreateTbllabelDto createDto)
    {
        var res = await _service.CreateLabelAsync(createDto);
        return StatusCode(res.StatusCode, res);
    }

    [HttpPut("labels/{id:int}")]
    public async Task<IActionResult> UpdateLabel(int id, [FromBody] UpdateTbllabelDto updateDto)
    {
        var res = await _service.UpdateLabelAsync(id, updateDto);
        return StatusCode(res.StatusCode, res);
    }

    [HttpDelete("labels/{id:int}")]
    public async Task<IActionResult> DeleteLabel(int id)
    {
        var res = await _service.DeleteLabelAsync(id);
        return StatusCode(res.StatusCode, res);
    }
}


