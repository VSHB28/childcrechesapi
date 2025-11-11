using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChildCreches.Controllers.Api;

/// <summary>
/// Location Controller - Manages geographical hierarchy (States, Districts, Blocks, GPs) with full CRUD operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class LocationMLController : ControllerBase
{
    private readonly ILocationService _locationService;
    private readonly ILogger<LocationMLController> _logger;

    public LocationMLController(ILocationService locationService, ILogger<LocationMLController> logger)
    {
        _locationService = locationService;
        _logger = logger;
    }

    #region State ML

    [HttpGet("states/ml")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationStateMLDto>>>> GetAllStateML()
    {
        try
        {
            var response = await _locationService.GetAllStatesMLAsync();
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all states (Multilingual)");
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationStateMLDto>>.ErrorResponse("Internal server error"));
        }
    }

    [HttpGet("states/{statetranslationid}")]
    public async Task<ActionResult<ApiResponseDto<LocationStateMLDto>>> GetState(int statetranslationid)
    {
        try
        {
            var response = await _locationService.GetStateMLByIdAsync(statetranslationid);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all states (ML)");
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationStateMLDto>>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPost("states")]
    public async Task<ActionResult<ApiResponseDto<LocationStateMLDto>>> CreateState([FromBody] LocationStateMLDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateStateMLAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetState), new { statetranslationid = response.Data!.StateId }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating state");
            return StatusCode(500, ApiResponseDto<LocationStateTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPut("states/{statetranslationid}")]
    public async Task<ActionResult<ApiResponseDto<LocationStateMLDto>>> UpdateState(int statetranslationid, [FromBody] updateLocationStateMLDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateStateMLAsync(statetranslationid, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating state with ID {StateId}", statetranslationid);
            return StatusCode(500, ApiResponseDto<LocationStateTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpDelete("states/{statetranslationid}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteState(int statetranslationid, [FromBody] deleteLocationStateMLDto updateDto)
    {
        try
        {
            var response = await _locationService.deleteStateMLAsync(statetranslationid, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting state with ID {StateId}", statetranslationid);
            return StatusCode(500, ApiResponseDto<bool>.ErrorResponse("Internal server error"));
        }
    }

    #endregion

    #region District ML

    [HttpGet("districts/ml")]
    public async Task<ActionResult<ApiResponseDto<LocationDistrictTranslationDto>>> GetAllDistrictML()
    {
        try
        {
            var response = await _locationService.GetAllDistrictsMLAsync();
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all District (Multilingual)");
            return StatusCode(500, ApiResponseDto<LocationDistrictTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpGet("districts/{DistrictTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationDistrictTranslationDto>>> GetDistrict(int DistrictTranslationId)
    {
        try
        {
            var response = await _locationService.GetDistrictMLByIdAsync(DistrictTranslationId);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving district with ID {DistrictId}", DistrictTranslationId);
            return StatusCode(500, ApiResponseDto<LocationDistrictTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPost("districts")]
    public async Task<ActionResult<ApiResponseDto<LocationDistrictTranslationDto>>> CreateDistrict([FromBody] LocationDistrictMLDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateDistrictMLAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetDistrict), new { DistrictTranslationId = response.Data!.DistrictID }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating district");
            return StatusCode(500, ApiResponseDto<LocationDistrictTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPut("districts/{DistrictTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationDistrictTranslationDto>>> UpdateDistrict(int DistrictTranslationId, [FromBody] updateLocationDistrictMLDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateDistrictMLAsync(DistrictTranslationId, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating district with ID {DistrictId}", DistrictTranslationId);
            return StatusCode(500, ApiResponseDto<LocationDistrictTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpDelete("districts/{DistrictTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationDistrictTranslationDto>>> DeleteDistrict(int DistrictTranslationId, [FromBody] deleteLocationDistrictMLDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.DeleteDistrictMLAsync(DistrictTranslationId, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating the status of district with ID {DistrictId}", DistrictTranslationId);
            return StatusCode(500, ApiResponseDto<LocationDistrictTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    #endregion

    #region Block ML

    [HttpGet("blocks/ml")]
    public async Task<ActionResult<ApiResponseDto<LocationBlockTranslationDto>>> GetAllBlocksML()
    {
        try
        {
            var response = await _locationService.GetAllBlocksMLAsync();
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all Blocks (Multilingual)");
            return StatusCode(500, ApiResponseDto<LocationBlockTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpGet("blocks/{BlockTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationBlockTranslationDto>>> GetBlock(int BlockTranslationId)
    {
        try
        {
            var response = await _locationService.GetBlockMLByIdAsync(BlockTranslationId);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving block with ID {BlockId}", BlockTranslationId);
            return StatusCode(500, ApiResponseDto<LocationBlockTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPost("blocks")]
    public async Task<ActionResult<ApiResponseDto<LocationBlockTranslationDto>>> CreateBlock([FromBody] LocationBlockMLDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateBlockMLAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetBlock), new { BlockTranslationId = response.Data!.BlockId }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating block");
            return StatusCode(500, ApiResponseDto<LocationBlockTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPut("blocks/{BlockTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationBlockTranslationDto>>> UpdateBlock(int BlockTranslationId, [FromBody] updateLocationBlockMLDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateBlockMLAsync(BlockTranslationId, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating block with ID {BlockId}", BlockTranslationId);
            return StatusCode(500, ApiResponseDto<LocationBlockTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpDelete("blocks/{BlockTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationBlockTranslationDto>>> DeleteBlock(int BlockTranslationId, [FromBody] deleteLocationBlockMLDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.DeleteBlockMLAsync(BlockTranslationId, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating block with ID {BlockId}", BlockTranslationId);
            return StatusCode(500, ApiResponseDto<LocationBlockTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    #endregion

    #region GP ML

    [HttpGet("gp/ml")]
    public async Task<ActionResult<ApiResponseDto<LocationGpTranslationDto>>> GetAllGpML()
    {
        try
        {
            var response = await _locationService.GetAllGpMLAsync();
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all GP (Multilingual)");
            return StatusCode(500, ApiResponseDto<LocationGpTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpGet("gps/{GpTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationGpTranslationDto>>> GetGp(int GpTranslationId)
    {
        try
        {
            var response = await _locationService.GetGpMLByIdAsync(GpTranslationId);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GP with ID {VillageId}", GpTranslationId);
            return StatusCode(500, ApiResponseDto<LocationGpTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPost("gps")]
    public async Task<ActionResult<ApiResponseDto<LocationGpTranslationDto>>> CreateGp([FromBody] LocationGpMLDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateGPMLAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetGp), new { GpTranslationId = response.Data!.GpID }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating GP");
            return StatusCode(500, ApiResponseDto<LocationGpTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPut("gps/{GpTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationGpTranslationDto>>> UpdateGp(int GpTranslationId, [FromBody] updateLocationGpMLDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateGpMLAsync(GpTranslationId, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating GP with ID {VillageId}", GpTranslationId);
            return StatusCode(500, ApiResponseDto<LocationGpTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpDelete("gps/{GpTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationGpTranslationDto>>> DeleteGp(int GpTranslationId, [FromBody] deleteLocationGpMLDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.DeleteGpMLAsync(GpTranslationId, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating GP with ID {VillageId}", GpTranslationId);
            return StatusCode(500, ApiResponseDto<LocationGpTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    #endregion

    #region Village ML

    [HttpGet("village/ml")]
    public async Task<ActionResult<ApiResponseDto<LocationGpTranslationDto>>> GetAllVillagesML()
    {
        try
        {
            var response = await _locationService.GetAllVillageMLAsync();
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all village (Multilingual)");
            return StatusCode(500, ApiResponseDto<LocationGpTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpGet("villages/{VillageTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationVillageTranslationDto>>> GetVillage(int VillageTranslationId)
    {
        try
        {
            var response = await _locationService.GetVillageMLByIdAsync(VillageTranslationId);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving village with ID {VillageId}", VillageTranslationId);
            return StatusCode(500, ApiResponseDto<LocationVillageTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPost("villages")]
    public async Task<ActionResult<ApiResponseDto<LocationVillageTranslationDto>>> CreateVillage([FromBody] LocationVillageMLDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateVillageMLAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetVillage), new { VillageTranslationId = response.Data!.VillageID }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating village");
            return StatusCode(500, ApiResponseDto<LocationVillageTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpPut("villages/{VillageTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationVillageTranslationDto>>> UpdateVillage(int VillageTranslationId, [FromBody] updateLocationVillageMLDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateVillageMLAsync(VillageTranslationId, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating village with ID {VillageId}", VillageTranslationId);
            return StatusCode(500, ApiResponseDto<LocationVillageTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    [HttpDelete("villages/{VillageTranslationId}")]
    public async Task<ActionResult<ApiResponseDto<LocationVillageTranslationDto>>> DeleteVillage(int VillageTranslationId, [FromBody] deleteLocationVillageMLDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.DeleteVillageMLAsync(VillageTranslationId, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating village with ID {VillageId}", VillageTranslationId);
            return StatusCode(500, ApiResponseDto<LocationVillageTranslationDto>.ErrorResponse("Internal server error"));
        }
    }

    #endregion
}
