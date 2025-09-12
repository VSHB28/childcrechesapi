using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using Microsoft.Extensions.Logging;

namespace ChildApp_BRD.Services;

/// <summary>
/// Service for Location operations (States, Districts, Blocks, GPs) with full CRUD functionality
/// </summary>
public class LocationService : ILocationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<LocationService> _logger;

    public LocationService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<LocationService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    #region State Operations

    public async Task<ApiResponseDto<IEnumerable<LocationStateDto>>> GetStatesAsync()
    {
        try
        {
            var states = await _unitOfWork.Repository<Locationstate>()
                .GetAllByConditionAsync(s => s.Isactive == true);

            var stateDtos = _mapper.Map<IEnumerable<LocationStateDto>>(states)
                .OrderBy(s => s.StateName);

            return ApiResponseDto<IEnumerable<LocationStateDto>>.SuccessResponse(stateDtos, "States retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving states");
            return ApiResponseDto<IEnumerable<LocationStateDto>>.ErrorResponse("An error occurred while retrieving states");
        }
    }

    public async Task<ApiResponseDto<LocationStateDto>> GetStateByIdAsync(int id)
    {
        try
        {
            var state = await _unitOfWork.Repository<Locationstate>()
                .GetByIdAsync(id);

            if (state == null || state.Isactive != true)
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State not found");
            }

            var stateDto = _mapper.Map<LocationStateDto>(state);
            return ApiResponseDto<LocationStateDto>.SuccessResponse(stateDto, "State retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving state with ID {StateId}", id);
            return ApiResponseDto<LocationStateDto>.ErrorResponse("An error occurred while retrieving state");
        }
    }

    public async Task<ApiResponseDto<LocationStateDto>> CreateStateAsync(CreateLocationStateDto createDto)
    {
        try
        {
            var state = _mapper.Map<Locationstate>(createDto);
            state.Isactive = true;

            await _unitOfWork.Repository<Locationstate>().AddAsync(state);
            await _unitOfWork.SaveChangesAsync();

            var stateDto = _mapper.Map<LocationStateDto>(state);
            return ApiResponseDto<LocationStateDto>.SuccessResponse(stateDto, "State created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating state");
            return ApiResponseDto<LocationStateDto>.ErrorResponse("An error occurred while creating state");
        }
    }

    public async Task<ApiResponseDto<LocationStateDto>> UpdateStateAsync(int id, UpdateLocationStateDto updateDto)
    {
        try
        {
            var state = await _unitOfWork.Repository<Locationstate>().GetByIdAsync(id);
            if (state == null || state.Isactive != true)
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State not found");
            }

            _mapper.Map(updateDto, state);
            _unitOfWork.Repository<Locationstate>().Update(state);
            await _unitOfWork.SaveChangesAsync();

            var stateDto = _mapper.Map<LocationStateDto>(state);
            return ApiResponseDto<LocationStateDto>.SuccessResponse(stateDto, "State updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating state with ID {StateId}", id);
            return ApiResponseDto<LocationStateDto>.ErrorResponse("An error occurred while updating state");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteStateAsync(int id)
    {
        try
        {
            var state = await _unitOfWork.Repository<Locationstate>().GetByIdAsync(id);
            if (state == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("State not found");
            }

            // Soft delete
            state.Isactive = false;
            _unitOfWork.Repository<Locationstate>().Update(state);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "State deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting state with ID {StateId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting state");
        }
    }

    #endregion

    #region District Operations

    public async Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsAsync()
    {
        try
        {
            var districts = await _unitOfWork.Repository<Locationdistrict>()
                .GetAllByConditionAsync(d => d.Isactive == true);

            var districtDtos = _mapper.Map<IEnumerable<LocationDistrictDto>>(districts)
                .OrderBy(d => d.DistrictName);

            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.SuccessResponse(districtDtos, "Districts retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving districts");
            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.ErrorResponse("An error occurred while retrieving districts");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int stateId)
    {
        try
        {
            var districts = await _unitOfWork.Repository<Locationdistrict>()
                .GetAllByConditionAsync(d => d.Stateid == stateId && d.Isactive == true);

            var districtDtos = _mapper.Map<IEnumerable<LocationDistrictDto>>(districts)
                .OrderBy(d => d.DistrictName);

            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.SuccessResponse(districtDtos, $"Districts for state {stateId} retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving districts for state {StateId}", stateId);
            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.ErrorResponse("An error occurred while retrieving districts");
        }
    }

    public async Task<ApiResponseDto<LocationDistrictDto>> GetDistrictByIdAsync(int id)
    {
        try
        {
            var district = await _unitOfWork.Repository<Locationdistrict>().GetByIdAsync(id);
            if (district == null || district.Isactive != true)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District not found");
            }

            var districtDto = _mapper.Map<LocationDistrictDto>(district);
            return ApiResponseDto<LocationDistrictDto>.SuccessResponse(districtDto, "District retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving district with ID {DistrictId}", id);
            return ApiResponseDto<LocationDistrictDto>.ErrorResponse("An error occurred while retrieving district");
        }
    }

    public async Task<ApiResponseDto<LocationDistrictDto>> CreateDistrictAsync(CreateLocationDistrictDto createDto)
    {
        try
        {
            var district = _mapper.Map<Locationdistrict>(createDto);
            district.Isactive = true;

            await _unitOfWork.Repository<Locationdistrict>().AddAsync(district);
            await _unitOfWork.SaveChangesAsync();

            var districtDto = _mapper.Map<LocationDistrictDto>(district);
            return ApiResponseDto<LocationDistrictDto>.SuccessResponse(districtDto, "District created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating district");
            return ApiResponseDto<LocationDistrictDto>.ErrorResponse("An error occurred while creating district");
        }
    }

    public async Task<ApiResponseDto<LocationDistrictDto>> UpdateDistrictAsync(int id, UpdateLocationDistrictDto updateDto)
    {
        try
        {
            var district = await _unitOfWork.Repository<Locationdistrict>().GetByIdAsync(id);
            if (district == null || district.Isactive != true)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District not found");
            }

            _mapper.Map(updateDto, district);
            _unitOfWork.Repository<Locationdistrict>().Update(district);
            await _unitOfWork.SaveChangesAsync();

            var districtDto = _mapper.Map<LocationDistrictDto>(district);
            return ApiResponseDto<LocationDistrictDto>.SuccessResponse(districtDto, "District updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating district with ID {DistrictId}", id);
            return ApiResponseDto<LocationDistrictDto>.ErrorResponse("An error occurred while updating district");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteDistrictAsync(int id)
    {
        try
        {
            var district = await _unitOfWork.Repository<Locationdistrict>().GetByIdAsync(id);
            if (district == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("District not found");
            }

            // Soft delete
            district.Isactive = false;
            _unitOfWork.Repository<Locationdistrict>().Update(district);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "District deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting district with ID {DistrictId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting district");
        }
    }

    #endregion

    #region Block Operations

    public async Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksAsync()
    {
        try
        {
            var blocks = await _unitOfWork.Repository<Locationblock>()
                .GetAllByConditionAsync(b => b.Isactive == true);

            var blockDtos = _mapper.Map<IEnumerable<LocationBlockDto>>(blocks)
                .OrderBy(b => b.BlockName);

            return ApiResponseDto<IEnumerable<LocationBlockDto>>.SuccessResponse(blockDtos, "Blocks retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blocks");
            return ApiResponseDto<IEnumerable<LocationBlockDto>>.ErrorResponse("An error occurred while retrieving blocks");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int districtId)
    {
        try
        {
            var blocks = await _unitOfWork.Repository<Locationblock>()
                .GetAllByConditionAsync(b => b.Districtid == districtId && b.Isactive == true);

            var blockDtos = _mapper.Map<IEnumerable<LocationBlockDto>>(blocks)
                .OrderBy(b => b.BlockName);

            return ApiResponseDto<IEnumerable<LocationBlockDto>>.SuccessResponse(blockDtos, $"Blocks for district {districtId} retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blocks for district {DistrictId}", districtId);
            return ApiResponseDto<IEnumerable<LocationBlockDto>>.ErrorResponse("An error occurred while retrieving blocks");
        }
    }

    public async Task<ApiResponseDto<LocationBlockDto>> GetBlockByIdAsync(int id)
    {
        try
        {
            var block = await _unitOfWork.Repository<Locationblock>().GetByIdAsync(id);
            if (block == null || block.Isactive != true)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block not found");
            }

            var blockDto = _mapper.Map<LocationBlockDto>(block);
            return ApiResponseDto<LocationBlockDto>.SuccessResponse(blockDto, "Block retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving block with ID {BlockId}", id);
            return ApiResponseDto<LocationBlockDto>.ErrorResponse("An error occurred while retrieving block");
        }
    }

    public async Task<ApiResponseDto<LocationBlockDto>> CreateBlockAsync(CreateLocationBlockDto createDto)
    {
        try
        {
            var block = _mapper.Map<Locationblock>(createDto);
            block.Isactive = true;

            await _unitOfWork.Repository<Locationblock>().AddAsync(block);
            await _unitOfWork.SaveChangesAsync();

            var blockDto = _mapper.Map<LocationBlockDto>(block);
            return ApiResponseDto<LocationBlockDto>.SuccessResponse(blockDto, "Block created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating block");
            return ApiResponseDto<LocationBlockDto>.ErrorResponse("An error occurred while creating block");
        }
    }

    public async Task<ApiResponseDto<LocationBlockDto>> UpdateBlockAsync(int id, UpdateLocationBlockDto updateDto)
    {
        try
        {
            var block = await _unitOfWork.Repository<Locationblock>().GetByIdAsync(id);
            if (block == null || block.Isactive != true)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block not found");
            }

            _mapper.Map(updateDto, block);
            _unitOfWork.Repository<Locationblock>().Update(block);
            await _unitOfWork.SaveChangesAsync();

            var blockDto = _mapper.Map<LocationBlockDto>(block);
            return ApiResponseDto<LocationBlockDto>.SuccessResponse(blockDto, "Block updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating block with ID {BlockId}", id);
            return ApiResponseDto<LocationBlockDto>.ErrorResponse("An error occurred while updating block");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteBlockAsync(int id)
    {
        try
        {
            var block = await _unitOfWork.Repository<Locationblock>().GetByIdAsync(id);
            if (block == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Block not found");
            }

            // Soft delete
            block.Isactive = false;
            _unitOfWork.Repository<Locationblock>().Update(block);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Block deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting block with ID {BlockId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting block");
        }
    }

    #endregion

    #region GP Operations

    public async Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsAsync()
    {
        try
        {
            var gps = await _unitOfWork.Repository<Locationgp>()
                .GetAllByConditionAsync(g => g.Isactive == true);

            var gpDtos = _mapper.Map<IEnumerable<LocationGpDto>>(gps)
                .OrderBy(g => g.GpName);

            return ApiResponseDto<IEnumerable<LocationGpDto>>.SuccessResponse(gpDtos, "GPs retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GPs");
            return ApiResponseDto<IEnumerable<LocationGpDto>>.ErrorResponse("An error occurred while retrieving GPs");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsByBlockIdAsync(int blockId)
    {
        try
        {
            var gps = await _unitOfWork.Repository<Locationgp>()
                .GetAllByConditionAsync(g => g.Blockid == blockId && g.Isactive == true);

            var gpDtos = _mapper.Map<IEnumerable<LocationGpDto>>(gps)
                .OrderBy(g => g.GpName);

            return ApiResponseDto<IEnumerable<LocationGpDto>>.SuccessResponse(gpDtos, $"GPs for block {blockId} retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GPs for block {BlockId}", blockId);
            return ApiResponseDto<IEnumerable<LocationGpDto>>.ErrorResponse("An error occurred while retrieving GPs");
        }
    }

    public async Task<ApiResponseDto<LocationGpDto>> GetGpByIdAsync(int id)
    {
        try
        {
            var gp = await _unitOfWork.Repository<Locationgp>().GetByIdAsync(id);
            if (gp == null || gp.Isactive != true)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("GP not found");
            }

            var gpDto = _mapper.Map<LocationGpDto>(gp);
            return ApiResponseDto<LocationGpDto>.SuccessResponse(gpDto, "GP retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GP with ID {GpId}", id);
            return ApiResponseDto<LocationGpDto>.ErrorResponse("An error occurred while retrieving GP");
        }
    }

    public async Task<ApiResponseDto<LocationGpDto>> CreateGpAsync(CreateLocationGpDto createDto)
    {
        try
        {
            var gp = _mapper.Map<Locationgp>(createDto);
            gp.Isactive = true;

            await _unitOfWork.Repository<Locationgp>().AddAsync(gp);
            await _unitOfWork.SaveChangesAsync();

            var gpDto = _mapper.Map<LocationGpDto>(gp);
            return ApiResponseDto<LocationGpDto>.SuccessResponse(gpDto, "GP created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating GP");
            return ApiResponseDto<LocationGpDto>.ErrorResponse("An error occurred while creating GP");
        }
    }

    public async Task<ApiResponseDto<LocationGpDto>> UpdateGpAsync(int id, UpdateLocationGpDto updateDto)
    {
        try
        {
            var gp = await _unitOfWork.Repository<Locationgp>().GetByIdAsync(id);
            if (gp == null || gp.Isactive != true)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("GP not found");
            }

            _mapper.Map(updateDto, gp);
            _unitOfWork.Repository<Locationgp>().Update(gp);
            await _unitOfWork.SaveChangesAsync();

            var gpDto = _mapper.Map<LocationGpDto>(gp);
            return ApiResponseDto<LocationGpDto>.SuccessResponse(gpDto, "GP updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating GP with ID {GpId}", id);
            return ApiResponseDto<LocationGpDto>.ErrorResponse("An error occurred while updating GP");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteGpAsync(int id)
    {
        try
        {
            var gp = await _unitOfWork.Repository<Locationgp>().GetByIdAsync(id);
            if (gp == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("GP not found");
            }

            // Soft delete
            gp.Isactive = false;
            _unitOfWork.Repository<Locationgp>().Update(gp);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "GP deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting GP with ID {GpId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting GP");
        }
    }

    #endregion
}
