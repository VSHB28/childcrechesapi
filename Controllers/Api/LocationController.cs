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
public class LocationController : ControllerBase
{
    private readonly ILocationService _locationService;
    private readonly ILogger<LocationController> _logger;

    public LocationController(ILocationService locationService, ILogger<LocationController> logger)
    {
        _locationService = locationService;
        _logger = logger;
    }

    #region State Endpoints

    /// <summary>
    /// Get all states
    /// </summary>
    [HttpGet("states")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationStateDto>>>> GetStates()
    {
        try
        {
            var response = await _locationService.GetStatesAsync();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving states");
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationStateDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get all states with pagination
    /// </summary>
    [HttpGet("states/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<LocationStateDto>>>> GetStatesPaginated([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var response = await _locationService.GetStatesAsync(pagination);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated states");
            return StatusCode(500, ApiResponseDto<PaginatedResponseDto<LocationStateDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get state by ID
    /// </summary>
    [HttpGet("states/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationStateDto>>> GetState(int id)
    {
        try
        {
            var response = await _locationService.GetStateByIdAsync(id);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving state with ID {StateId}", id);
            return StatusCode(500, ApiResponseDto<LocationStateDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Create new state
    /// </summary>
    [HttpPost("states")]
    public async Task<ActionResult<ApiResponseDto<LocationStateDto>>> CreateState([FromBody] CreateLocationStateDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateStateAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetState), new { id = response.Data!.StateId }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating state");
            return StatusCode(500, ApiResponseDto<LocationStateDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Update state
    /// </summary>
    [HttpPut("states/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationStateDto>>> UpdateState(int id, [FromBody] UpdateLocationStateDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateStateAsync(id, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating state with ID {StateId}", id);
            return StatusCode(500, ApiResponseDto<LocationStateDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Delete state (soft delete)
    /// </summary>
    [HttpDelete("states/{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteState(int id)
    {
        try
        {
            var response = await _locationService.DeleteStateAsync(id);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting state with ID {StateId}", id);
            return StatusCode(500, ApiResponseDto<bool>.ErrorResponse("Internal server error"));
        }
    }

    #endregion

    #region District Endpoints

    /// <summary>
    /// Get all districts
    /// </summary>
    [HttpGet("districts")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationDistrictDto>>>> GetDistricts()
    {
        try
        {
            var response = await _locationService.GetDistrictsAsync();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving districts");
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationDistrictDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get all districts with pagination
    /// </summary>
    [HttpGet("districts/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>>> GetDistrictsPaginated([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var response = await _locationService.GetDistrictsAsync(pagination);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated districts");
            return StatusCode(500, ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get districts by state ID
    /// </summary>
    [HttpGet("states/{StateId}/districts")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationDistrictDto>>>> GetDistrictsByState(int StateId)
    {
        try
        {
            var response = await _locationService.GetDistrictsByStateIdAsync(StateId);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving districts for state {StateId}", StateId);
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationDistrictDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get districts by state ID with pagination
    /// </summary>
    [HttpGet("states/{StateId}/districts/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>>> GetDistrictsByStatePaginated(int StateId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var response = await _locationService.GetDistrictsByStateIdAsync(StateId, pagination);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated districts for state {StateId}", StateId);
            return StatusCode(500, ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get district by ID
    /// </summary>
    [HttpGet("districts/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationDistrictDto>>> GetDistrict(int id)
    {
        try
        {
            var response = await _locationService.GetDistrictByIdAsync(id);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving district with ID {DistrictId}", id);
            return StatusCode(500, ApiResponseDto<LocationDistrictDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Create new district
    /// </summary>
    [HttpPost("districts")]
    public async Task<ActionResult<ApiResponseDto<LocationDistrictDto>>> CreateDistrict([FromBody] CreateLocationDistrictDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateDistrictAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetDistrict), new { id = response.Data!.DistrictId }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating district");
            return StatusCode(500, ApiResponseDto<LocationDistrictDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Update district
    /// </summary>
    [HttpPut("districts/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationDistrictDto>>> UpdateDistrict(int id, [FromBody] UpdateLocationDistrictDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateDistrictAsync(id, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating district with ID {DistrictId}", id);
            return StatusCode(500, ApiResponseDto<LocationDistrictDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Delete district (soft delete)
    /// </summary>
    [HttpDelete("districts/{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteDistrict(int id)
    {
        try
        {
            var response = await _locationService.DeleteDistrictAsync(id);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting district with ID {DistrictId}", id);
            return StatusCode(500, ApiResponseDto<bool>.ErrorResponse("Internal server error"));
        }
    }

    #endregion

    #region Block Endpoints

    /// <summary>
    /// Get all blocks
    /// </summary>
    [HttpGet("blocks")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationBlockDto>>>> GetBlocks()
    {
        try
        {
            var response = await _locationService.GetBlocksAsync();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blocks");
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationBlockDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get all blocks with pagination
    /// </summary>
    [HttpGet("blocks/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>>> GetBlocksPaginated([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var response = await _locationService.GetBlocksAsync(pagination);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated blocks");
            return StatusCode(500, ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get blocks by district ID
    /// </summary>
    [HttpGet("districts/{DistrictId}/blocks")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationBlockDto>>>> GetBlocksByDistrict(int DistrictId)
    {
        try
        {
            var response = await _locationService.GetBlocksByDistrictIdAsync(DistrictId);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blocks for district {DistrictId}", DistrictId);
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationBlockDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get blocks by district ID with pagination
    /// </summary>
    [HttpGet("districts/{DistrictId}/blocks/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>>> GetBlocksByDistrictPaginated(int DistrictId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var response = await _locationService.GetBlocksByDistrictIdAsync(DistrictId, pagination);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated blocks for district {DistrictId}", DistrictId);
            return StatusCode(500, ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get block by ID
    /// </summary>
    [HttpGet("blocks/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationBlockDto>>> GetBlock(int id)
    {
        try
        {
            var response = await _locationService.GetBlockByIdAsync(id);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving block with ID {BlockId}", id);
            return StatusCode(500, ApiResponseDto<LocationBlockDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Create new block
    /// </summary>
    [HttpPost("blocks")]
    public async Task<ActionResult<ApiResponseDto<LocationBlockDto>>> CreateBlock([FromBody] CreateLocationBlockDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateBlockAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetBlock), new { id = response.Data!.BlockId }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating block");
            return StatusCode(500, ApiResponseDto<LocationBlockDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Update block
    /// </summary>
    [HttpPut("blocks/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationBlockDto>>> UpdateBlock(int id, [FromBody] UpdateLocationBlockDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateBlockAsync(id, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating block with ID {BlockId}", id);
            return StatusCode(500, ApiResponseDto<LocationBlockDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Delete block (soft delete)
    /// </summary>
    [HttpDelete("blocks/{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteBlock(int id)
    {
        try
        {
            var response = await _locationService.DeleteBlockAsync(id);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting block with ID {BlockId}", id);
            return StatusCode(500, ApiResponseDto<bool>.ErrorResponse("Internal server error"));
        }
    }

    #endregion

    #region GP Endpoints


    [HttpGet("gps")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationGpDto>>>> GetGps()
    {
        try
        {
            var response = await _locationService.GetGpsAsync();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GPs");
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationGpDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get all GPs with pagination
    /// </summary>
    [HttpGet("gps/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>>> GetGpsPaginated([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var response = await _locationService.GetGpsAsync(pagination);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated GPs");
            return StatusCode(500, ApiResponseDto<PaginatedResponseDto<LocationGpDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get GPs by block ID
    /// </summary>
    [HttpGet("blocks/{BlockId}/gps")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationGpDto>>>> GetGpsByBlock(int BlockId)
    {
        try
        {
            var response = await _locationService.GetGpsByBlockIdAsync(BlockId);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GPs for block {BlockId}", BlockId);
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationGpDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get GPs by block ID with pagination
    /// </summary>
    [HttpGet("blocks/{BlockId}/gps/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>>> GetGpsByBlockPaginated(int BlockId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var response = await _locationService.GetGpsByBlockIdAsync(BlockId, pagination);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated GPs for block {BlockId}", BlockId);
            return StatusCode(500, ApiResponseDto<PaginatedResponseDto<LocationGpDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get GP by ID
    /// </summary>
    [HttpGet("gps/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationGpDto>>> GetGp(int id)
    {
        try
        {
            var response = await _locationService.GetGpByIdAsync(id);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GP with ID {VillageId}", id);
            return StatusCode(500, ApiResponseDto<LocationGpDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Create new GP
    /// </summary>
    [HttpPost("gps")]
    public async Task<ActionResult<ApiResponseDto<LocationGpDto>>> CreateGp([FromBody] CreateLocationGpDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateGpAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetGp), new { id = response.Data!.GpId }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating GP");
            return StatusCode(500, ApiResponseDto<LocationGpDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Update GP
    /// </summary>
    [HttpPut("gps/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationGpDto>>> UpdateGp(int id, [FromBody] UpdateLocationGpDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateGpAsync(id, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating GP with ID {VillageId}", id);
            return StatusCode(500, ApiResponseDto<LocationGpDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Delete GP (soft delete)
    /// </summary>
    [HttpDelete("gps/{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteGp(int id)
    {
        try
        {
            var response = await _locationService.DeleteGpAsync(id);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting GP with ID {VillageId}", id);
            return StatusCode(500, ApiResponseDto<bool>.ErrorResponse("Internal server error"));
        }
    }

    #endregion

    #region Village Endpoints

    /// <summary>
    /// Get all villages
    /// </summary>
    [HttpGet("villages")]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationVillageDto>>>> GetVillages()
    {
        try
        {
            var response = await _locationService.GetVillagesAsync();
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving villages");
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationVillageDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get all villages with pagination
    /// </summary>
    [HttpGet("villages/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>>> GetVillagesPaginated([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var response = await _locationService.GetVillagesAsync(pagination);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated villages");
            return StatusCode(500, ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get villages by GP ID
    /// </summary>

    [HttpGet("villages/{GpId}/gps")]

    public async Task<ActionResult<ApiResponseDto<IEnumerable<LocationVillageDto>>>> GetVillagesByGp(int GpId)
    {
        try
        {
            var response = await _locationService.GetVillagesByGpIdAsync(GpId);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving villages for GP {GpId}", GpId);
            return StatusCode(500, ApiResponseDto<IEnumerable<LocationVillageDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get villages by GP ID with pagination
    /// </summary>
    /// 
    [HttpGet("villages/{GpId}/gps/paginated")]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>>> GetVillagesByGpPaginated(int GpId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var response = await _locationService.GetVillagesByGpIdAsync(GpId, pagination);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated villages for GP {GpId}", GpId);
            return StatusCode(500, ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Get village by ID
    /// </summary>
    [HttpGet("villages/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationVillageDto>>> GetVillage(int id)
    {
        try
        {
            var response = await _locationService.GetVillageByIdAsync(id);
            if (!response.Success)
            {
                return NotFound(response);
            }
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving village with ID {VillageId}", id);
            return StatusCode(500, ApiResponseDto<LocationVillageDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Create new village
    /// </summary>
    [HttpPost("villages")]
    public async Task<ActionResult<ApiResponseDto<LocationVillageDto>>> CreateVillage([FromBody] CreateLocationVillageDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.CreateVillageAsync(createDto);
            if (!response.Success)
            {
                return StatusCode(response.StatusCode, response);
            }

            return CreatedAtAction(nameof(GetVillage), new { id = response.Data!.VillageId }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating village");
            return StatusCode(500, ApiResponseDto<LocationVillageDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Update village
    /// </summary>
    [HttpPut("villages/{id}")]
    public async Task<ActionResult<ApiResponseDto<LocationVillageDto>>> UpdateVillage(int id, [FromBody] UpdateLocationVillageDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _locationService.UpdateVillageAsync(id, updateDto);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating village with ID {VillageId}", id);
            return StatusCode(500, ApiResponseDto<LocationVillageDto>.ErrorResponse("Internal server error"));
        }
    }

    /// <summary>
    /// Delete village (soft delete)
    /// </summary>
    [HttpDelete("villages/{id}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> DeleteVillage(int id)
    {
        try
        {
            var response = await _locationService.DeleteVillageAsync(id);
            if (!response.Success)
            {
                return response.Message.Contains("not found") ? NotFound(response) : BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting village with ID {VillageId}", id);
            return StatusCode(500, ApiResponseDto<bool>.ErrorResponse("Internal server error"));
        }
    }

    #endregion
}
