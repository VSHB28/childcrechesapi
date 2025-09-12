using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using Microsoft.Extensions.Logging;

namespace ChildApp_BRD.Services;

/// <summary>
/// Service for Location operations (States, Districts, Blocks, GPs)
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
}
