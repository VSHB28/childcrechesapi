using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;

namespace ChildApp_BRD.Services;

public class LocationService : ILocationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<LocationService> _logger;

    // Default language code - you can make this configurable
    private const int DefaultLanguageCode = 1; // English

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
                .GetAllAsync();

            var stateDtos = _mapper.Map<IEnumerable<LocationStateDto>>(states);
            return ApiResponseDto<IEnumerable<LocationStateDto>>.SuccessResponse(stateDtos, "States retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving states");
            return ApiResponseDto<IEnumerable<LocationStateDto>>.ErrorResponse("An error occurred while retrieving states", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationStateDto>>> GetStatesAsync(PaginationDto pagination)
    {
        try
        {
            var states = await _unitOfWork.Repository<Locationstate>()
                .GetAllAsync();

            var totalRecords = states.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedStates = states
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            var stateDtos = _mapper.Map<IEnumerable<LocationStateDto>>(paginatedStates);

            var paginatedResponse = new PaginatedResponseDto<LocationStateDto>
            {
                Data = stateDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<LocationStateDto>>.SuccessResponse(paginatedResponse, "States retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving states with pagination");
            return ApiResponseDto<PaginatedResponseDto<LocationStateDto>>.ErrorResponse("An error occurred while retrieving states", 500);
        }
    }

    public async Task<ApiResponseDto<LocationStateDto>> GetStateByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("Valid State ID is required", 400);
            }

            var state = await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == id);

            if (state == null)
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State not found", 404);
            }

            var stateDto = _mapper.Map<LocationStateDto>(state);
            return ApiResponseDto<LocationStateDto>.SuccessResponse(stateDto, "State retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving state with ID {StateId}", id);
            return ApiResponseDto<LocationStateDto>.ErrorResponse("An error occurred while retrieving the state", 500);
        }
    }

    public async Task<ApiResponseDto<LocationStateDto>> CreateStateAsync(CreateLocationStateDto createDto)
    {
        try
        {
            // Validate input
            if (createDto == null)
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("Create data cannot be null", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.StateName))
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State name is required", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.StateCode))
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State code is required", 400);
            }

            // Check if state code already exists
            var existingState = await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Statecode == createDto.StateCode);

            if (existingState != null)
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State code already exists", 409);
            }

            // Map DTO to entity
            var newState = _mapper.Map<Locationstate>(createDto);
            newState.Statenode = createDto.StateName; // Assuming Statenode stores the state name
            newState.Isactive = createDto.IsActive;

            // Add to repository
            await _unitOfWork.Repository<Locationstate>().AddAsync(newState);
            await _unitOfWork.SaveChangesAsync();

            // Handle translations - save to ML table
            await SaveStateTranslationsAsync(newState.Stateid, createDto.Translations, createDto.StateName);

            // Map back to DTO
            var resultDto = _mapper.Map<LocationStateDto>(newState);

            return ApiResponseDto<LocationStateDto>.SuccessResponse(resultDto, "State created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating state: {StateName}", createDto?.StateName);
            return ApiResponseDto<LocationStateDto>.ErrorResponse("An error occurred while creating the state", 500);
        }
    }

    public async Task<ApiResponseDto<LocationStateDto>> UpdateStateAsync(int id, UpdateLocationStateDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("Valid State ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingState = await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == id);

            if (existingState == null)
            {
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State not found", 404);
            }

            // Check if state code already exists (if provided and different)
            if (!string.IsNullOrWhiteSpace(updateDto.StateCode) && updateDto.StateCode != existingState.Statecode)
            {
                var duplicateState = await _unitOfWork.Repository<Locationstate>()
                    .GetByConditionAsync(s => s.Statecode == updateDto.StateCode);

                if (duplicateState != null)
                {
                    return ApiResponseDto<LocationStateDto>.ErrorResponse("State code already exists", 409);
                }
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.StateName))
            {
                existingState.Statenode = updateDto.StateName;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.StateCode))
            {
                existingState.Statecode = updateDto.StateCode;
            }

            if (updateDto.IsActive.HasValue)
            {
                existingState.Isactive = updateDto.IsActive.Value;
            }

            _unitOfWork.Repository<Locationstate>().Update(existingState);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationStateDto>(existingState);

            return ApiResponseDto<LocationStateDto>.SuccessResponse(resultDto, "State updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating state with ID {StateId}", id);
            return ApiResponseDto<LocationStateDto>.ErrorResponse("An error occurred while updating the state", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteStateAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<bool>.ErrorResponse("Valid State ID is required", 400);
            }

            var state = await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == id);

            if (state == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("State not found", 404);
            }

            // Delete related translations first
            var translations = await _unitOfWork.Repository<Locationstatesml>()
                .GetAllByConditionAsync(t => t.Stateid == id);

            if (translations.Any())
            {
                _unitOfWork.Repository<Locationstatesml>().DeleteRange(translations);
            }

            // Delete the main state
            _unitOfWork.Repository<Locationstate>().Delete(state);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "State deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting state with ID {StateId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the state", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsAsync()
    {
        try
        {
            var districts = await _unitOfWork.Repository<Locationdistrict>()
                .GetAllAsync();

            var districtDtos = _mapper.Map<IEnumerable<LocationDistrictDto>>(districts);
            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.SuccessResponse(districtDtos, "Districts retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving districts");
            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.ErrorResponse("An error occurred while retrieving districts", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>> GetDistrictsAsync(PaginationDto pagination)
    {
        try
        {
            var districts = await _unitOfWork.Repository<Locationdistrict>()
                .GetAllAsync();

            var totalRecords = districts.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedDistricts = districts
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            var districtDtos = _mapper.Map<IEnumerable<LocationDistrictDto>>(paginatedDistricts);

            var paginatedResponse = new PaginatedResponseDto<LocationDistrictDto>
            {
                Data = districtDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>.SuccessResponse(paginatedResponse, "Districts retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving districts with pagination");
            return ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>.ErrorResponse("An error occurred while retrieving districts", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int stateId)
    {
        try
        {
            if (stateId <= 0)
            {
                return ApiResponseDto<IEnumerable<LocationDistrictDto>>.ErrorResponse("Valid State ID is required", 400);
            }

            // Get districts for the state
            var districts = await _unitOfWork.Repository<Locationdistrict>()
                .GetAllByConditionAsync(d => d.Stateid == stateId);

            if (!districts.Any())
            {
                var emptyDistrictDtos = new List<LocationDistrictDto>();
                return ApiResponseDto<IEnumerable<LocationDistrictDto>>.SuccessResponse(emptyDistrictDtos, "No districts found for this state");
            }

            // Get state information
            var state = await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == stateId);

            // Map districts to DTOs
            var districtDtos = _mapper.Map<IEnumerable<LocationDistrictDto>>(districts).ToList();

            // Populate state information for each district
            foreach (var districtDto in districtDtos)
            {
                if (state != null)
                {
                    districtDto.StateName = state.Statenode;
                }
            }

            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.SuccessResponse(districtDtos, "Districts retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving districts for state ID {StateId}", stateId);
            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.ErrorResponse($"An error occurred while retrieving districts for state ID {stateId}", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int stateId, PaginationDto pagination)
    {
        try
        {
            if (stateId <= 0)
            {
                return ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>.ErrorResponse("Valid State ID is required", 400);
            }

            // Get districts for the state
            var districts = await _unitOfWork.Repository<Locationdistrict>()
                .GetAllByConditionAsync(d => d.Stateid == stateId);

            // Get state information
            var state = await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == stateId);

            var totalRecords = districts.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedDistricts = districts
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            // Map districts to DTOs
            var districtDtos = _mapper.Map<IEnumerable<LocationDistrictDto>>(paginatedDistricts).ToList();

            // Populate state information for each district
            foreach (var districtDto in districtDtos)
            {
                if (state != null)
                {
                    districtDto.StateName = state.Statenode;
                }
            }

            var paginatedResponse = new PaginatedResponseDto<LocationDistrictDto>
            {
                Data = districtDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>.SuccessResponse(paginatedResponse, "Districts retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving districts for state ID {StateId} with pagination", stateId);
            return ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>.ErrorResponse($"An error occurred while retrieving districts for state ID {stateId}", 500);
        }
    }

    public async Task<ApiResponseDto<LocationDistrictDto>> GetDistrictByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("Valid District ID is required", 400);
            }

            var district = await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtid == id);

            if (district == null)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District not found", 404);
            }

            var districtDto = _mapper.Map<LocationDistrictDto>(district);
            return ApiResponseDto<LocationDistrictDto>.SuccessResponse(districtDto, "District retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving district with ID {DistrictId}", id);
            return ApiResponseDto<LocationDistrictDto>.ErrorResponse("An error occurred while retrieving the district", 500);
        }
    }

    public async Task<ApiResponseDto<LocationDistrictDto>> CreateDistrictAsync(CreateLocationDistrictDto createDto)
    {
        try
        {
            // Validate input
            if (createDto == null)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("Create data cannot be null", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.DistrictName))
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District name is required", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.DistrictCode))
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District code is required", 400);
            }

            if (createDto.StateId <= 0)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("Valid State ID is required", 400);
            }

            // Check if state exists
            var state = await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == createDto.StateId);

            if (state == null)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("State not found", 404);
            }

            // Check if district code already exists
            var existingDistrict = await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtcode == createDto.DistrictCode);

            if (existingDistrict != null)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District code already exists", 409);
            }

            // Map DTO to entity
            var newDistrict = _mapper.Map<Locationdistrict>(createDto);

            // Add to repository
            await _unitOfWork.Repository<Locationdistrict>().AddAsync(newDistrict);
            await _unitOfWork.SaveChangesAsync();

            // Handle translations - save to ML table
            await SaveDistrictTranslationsAsync(newDistrict.Districtid, createDto.StateId, createDto.Translations, createDto.DistrictName);

            // Map back to DTO
            var resultDto = _mapper.Map<LocationDistrictDto>(newDistrict);

            return ApiResponseDto<LocationDistrictDto>.SuccessResponse(resultDto, "District created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating district: {DistrictName}", createDto?.DistrictName);
            return ApiResponseDto<LocationDistrictDto>.ErrorResponse("An error occurred while creating the district", 500);
        }
    }

    public async Task<ApiResponseDto<LocationDistrictDto>> UpdateDistrictAsync(int id, UpdateLocationDistrictDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("Valid District ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingDistrict = await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtid == id);

            if (existingDistrict == null)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District not found", 404);
            }

            // Check if district code already exists (if provided and different)
            if (!string.IsNullOrWhiteSpace(updateDto.DistrictCode) && updateDto.DistrictCode != existingDistrict.Districtcode)
            {
                var duplicateDistrict = await _unitOfWork.Repository<Locationdistrict>()
                    .GetByConditionAsync(d => d.Districtcode == updateDto.DistrictCode);

                if (duplicateDistrict != null)
                {
                    return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District code already exists", 409);
                }
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.DistrictName))
            {
                existingDistrict.Districtname = updateDto.DistrictName;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.DistrictCode))
            {
                existingDistrict.Districtcode = updateDto.DistrictCode;
            }

            if (updateDto.StateId.HasValue)
            {
                existingDistrict.Stateid = updateDto.StateId.Value;
            }

            if (updateDto.IsActive.HasValue)
            {
                existingDistrict.Isactive = updateDto.IsActive.Value;
            }

            _unitOfWork.Repository<Locationdistrict>().Update(existingDistrict);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationDistrictDto>(existingDistrict);

            return ApiResponseDto<LocationDistrictDto>.SuccessResponse(resultDto, "District updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating district with ID {DistrictId}", id);
            return ApiResponseDto<LocationDistrictDto>.ErrorResponse("An error occurred while updating the district", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteDistrictAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<bool>.ErrorResponse("Valid District ID is required", 400);
            }

            var district = await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtid == id);

            if (district == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("District not found", 404);
            }

            // Delete related translations first
            var translations = await _unitOfWork.Repository<Locationdistrictsml>()
                .GetAllByConditionAsync(t => t.Districtid == id);

            if (translations.Any())
            {
                _unitOfWork.Repository<Locationdistrictsml>().DeleteRange(translations);
            }

            // Delete the main district
            _unitOfWork.Repository<Locationdistrict>().Delete(district);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "District deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting district with ID {DistrictId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the district", 500);
        }
    }

    public Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksAsync()
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>> GetBlocksAsync(PaginationDto pagination)
    {
        throw new NotImplementedException();
    }

    public async Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int districtId)
    {
        try
        {
            if (districtId <= 0)
            {
                return ApiResponseDto<IEnumerable<LocationBlockDto>>.ErrorResponse("Valid District ID is required", 400);
            }

            // Get blocks for the district
            var blocks = await _unitOfWork.Repository<Locationblock>()
                .GetAllByConditionAsync(b => b.Districtid == districtId);

            if (!blocks.Any())
            {
                var emptyBlockDtos = new List<LocationBlockDto>();
                return ApiResponseDto<IEnumerable<LocationBlockDto>>.SuccessResponse(emptyBlockDtos, "No blocks found for this district");
            }

            // Get district information to get state details
            var district = await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtid == districtId);

            // Get state information
            var state = district != null ? await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == district.Stateid) : null;

            // Map blocks to DTOs
            var blockDtos = _mapper.Map<IEnumerable<LocationBlockDto>>(blocks).ToList();

            // Populate district and state information for each block
            foreach (var blockDto in blockDtos)
            {
                if (district != null)
                {
                    blockDto.DistrictName = district.Districtname;
                    blockDto.StateId = district.Stateid;
                }

                if (state != null)
                {
                    blockDto.StateName = state.Statenode;
                }
            }

            return ApiResponseDto<IEnumerable<LocationBlockDto>>.SuccessResponse(blockDtos, "Blocks retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blocks for district ID {DistrictId}", districtId);
            return ApiResponseDto<IEnumerable<LocationBlockDto>>.ErrorResponse($"An error occurred while retrieving blocks for district ID {districtId}", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int districtId, PaginationDto pagination)
    {
        try
        {
            if (districtId <= 0)
            {
                return ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>.ErrorResponse("Valid District ID is required", 400);
            }

            // Get blocks for the district
            var blocks = await _unitOfWork.Repository<Locationblock>()
                .GetAllByConditionAsync(b => b.Districtid == districtId);

            // Get district information to get state details
            var district = await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtid == districtId);

            // Get state information
            var state = district != null ? await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == district.Stateid) : null;

            var totalRecords = blocks.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedBlocks = blocks
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            // Map blocks to DTOs
            var blockDtos = _mapper.Map<IEnumerable<LocationBlockDto>>(paginatedBlocks).ToList();

            // Populate district and state information for each block
            foreach (var blockDto in blockDtos)
            {
                if (district != null)
                {
                    blockDto.DistrictName = district.Districtname;
                    blockDto.StateId = district.Stateid;
                }

                if (state != null)
                {
                    blockDto.StateName = state.Statenode;
                }
            }

            var paginatedResponse = new PaginatedResponseDto<LocationBlockDto>
            {
                Data = blockDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>.SuccessResponse(paginatedResponse, "Blocks retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blocks for district ID {DistrictId} with pagination", districtId);
            return ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>.ErrorResponse($"An error occurred while retrieving blocks for district ID {districtId}", 500);
        }
    }

    public Task<ApiResponseDto<LocationBlockDto>> GetBlockByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<ApiResponseDto<LocationBlockDto>> CreateBlockAsync(CreateLocationBlockDto createDto)
    {
        try
        {
            // Validate input
            if (createDto == null)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Create data cannot be null", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.BlockName))
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block name is required", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.BlockCode))
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block code is required", 400);
            }

            if (createDto.DistrictId <= 0)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Valid District ID is required", 400);
            }

            // Check if district exists and get state ID
            var district = await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtid == createDto.DistrictId);

            if (district == null)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("District not found", 404);
            }

            // Check if block code already exists
            var existingBlock = await _unitOfWork.Repository<Locationblock>()
                .GetByConditionAsync(b => b.Blockcode == createDto.BlockCode);

            if (existingBlock != null)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block code already exists", 409);
            }

            // Map DTO to entity
            var newBlock = _mapper.Map<Locationblock>(createDto);

            // Add to repository
            await _unitOfWork.Repository<Locationblock>().AddAsync(newBlock);
            await _unitOfWork.SaveChangesAsync();

            // Handle translations - save to ML table
            await SaveBlockTranslationsAsync(newBlock.Blockid, createDto.DistrictId, district.Stateid, createDto.Translations, createDto.BlockName);

            // Map back to DTO
            var resultDto = _mapper.Map<LocationBlockDto>(newBlock);

            return ApiResponseDto<LocationBlockDto>.SuccessResponse(resultDto, "Block created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating block: {BlockName}", createDto?.BlockName);
            return ApiResponseDto<LocationBlockDto>.ErrorResponse("An error occurred while creating the block", 500);
        }
    }

    public async Task<ApiResponseDto<LocationBlockDto>> UpdateBlockAsync(int id, UpdateLocationBlockDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Valid Block ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingBlock = await _unitOfWork.Repository<Locationblock>()
                .GetByConditionAsync(b => b.Blockid == id);

            if (existingBlock == null)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block not found", 404);
            }

            // Check if block code already exists (if provided and different)
            if (!string.IsNullOrWhiteSpace(updateDto.BlockCode) && updateDto.BlockCode != existingBlock.Blockcode)
            {
                var duplicateBlock = await _unitOfWork.Repository<Locationblock>()
                    .GetByConditionAsync(b => b.Blockcode == updateDto.BlockCode);

                if (duplicateBlock != null)
                {
                    return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block code already exists", 409);
                }
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.BlockName))
            {
                existingBlock.Blockname = updateDto.BlockName;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.BlockCode))
            {
                existingBlock.Blockcode = updateDto.BlockCode;
            }

            if (updateDto.DistrictId.HasValue)
            {
                existingBlock.Districtid = updateDto.DistrictId.Value;
            }

            if (updateDto.IsActive.HasValue)
            {
                existingBlock.Isactive = updateDto.IsActive.Value;
            }

            _unitOfWork.Repository<Locationblock>().Update(existingBlock);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationBlockDto>(existingBlock);

            return ApiResponseDto<LocationBlockDto>.SuccessResponse(resultDto, "Block updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating block with ID {BlockId}", id);
            return ApiResponseDto<LocationBlockDto>.ErrorResponse("An error occurred while updating the block", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteBlockAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<bool>.ErrorResponse("Valid Block ID is required", 400);
            }

            var block = await _unitOfWork.Repository<Locationblock>()
                .GetByConditionAsync(b => b.Blockid == id);

            if (block == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Block not found", 404);
            }

            // Delete related translations first
            var translations = await _unitOfWork.Repository<Locationblocksml>()
                .GetAllByConditionAsync(t => t.Blockid == id);

            if (translations.Any())
            {
                _unitOfWork.Repository<Locationblocksml>().DeleteRange(translations);
            }

            // Delete the main block
            _unitOfWork.Repository<Locationblock>().Delete(block);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Block deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting block with ID {BlockId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the block", 500);
        }
    }

    public Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>> GetGpsAsync(PaginationDto pagination)
    {
        throw new NotImplementedException();
    }

    public async Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsByBlockIdAsync(int blockId)
    {
        try
        {
            if (blockId <= 0)
            {
                return ApiResponseDto<IEnumerable<LocationGpDto>>.ErrorResponse("Valid Block ID is required", 400);
            }

            // Get GPs for the block
            var gps = await _unitOfWork.Repository<Locationgp>()
                .GetAllByConditionAsync(g => g.Blockid == blockId);

            if (!gps.Any())
            {
                var emptyGpDtos = new List<LocationGpDto>();
                return ApiResponseDto<IEnumerable<LocationGpDto>>.SuccessResponse(emptyGpDtos, "No GPs found for this block");
            }

            // Get block information to get district details
            var block = await _unitOfWork.Repository<Locationblock>()
                .GetByConditionAsync(b => b.Blockid == blockId);

            // Get district information to get state details
            var district = block != null ? await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtid == block.Districtid) : null;

            // Get state information
            var state = district != null ? await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == district.Stateid) : null;

            // Map GPs to DTOs
            var gpDtos = _mapper.Map<IEnumerable<LocationGpDto>>(gps).ToList();

            // Populate block, district and state information for each GP
            foreach (var gpDto in gpDtos)
            {
                if (block != null)
                {
                    gpDto.BlockName = block.Blockname;
                    gpDto.DistrictId = block.Districtid;
                }

                if (district != null)
                {
                    gpDto.DistrictName = district.Districtname;
                    gpDto.StateId = district.Stateid;
                }

                if (state != null)
                {
                    gpDto.StateName = state.Statenode;
                }
            }

            return ApiResponseDto<IEnumerable<LocationGpDto>>.SuccessResponse(gpDtos, "GPs retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GPs for block ID {BlockId}", blockId);
            return ApiResponseDto<IEnumerable<LocationGpDto>>.ErrorResponse($"An error occurred while retrieving GPs for block ID {blockId}", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>> GetGpsByBlockIdAsync(int blockId, PaginationDto pagination)
    {
        try
        {
            if (blockId <= 0)
            {
                return ApiResponseDto<PaginatedResponseDto<LocationGpDto>>.ErrorResponse("Valid Block ID is required", 400);
            }

            // Get GPs for the block
            var gps = await _unitOfWork.Repository<Locationgp>()
                .GetAllByConditionAsync(g => g.Blockid == blockId);

            // Get block information to get district details
            var block = await _unitOfWork.Repository<Locationblock>()
                .GetByConditionAsync(b => b.Blockid == blockId);

            // Get district information to get state details
            var district = block != null ? await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtid == block.Districtid) : null;

            // Get state information
            var state = district != null ? await _unitOfWork.Repository<Locationstate>()
                .GetByConditionAsync(s => s.Stateid == district.Stateid) : null;

            var totalRecords = gps.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedGps = gps
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            // Map GPs to DTOs
            var gpDtos = _mapper.Map<IEnumerable<LocationGpDto>>(paginatedGps).ToList();

            // Populate block, district and state information for each GP
            foreach (var gpDto in gpDtos)
            {
                if (block != null)
                {
                    gpDto.BlockName = block.Blockname;
                    gpDto.DistrictId = block.Districtid;
                }

                if (district != null)
                {
                    gpDto.DistrictName = district.Districtname;
                    gpDto.StateId = district.Stateid;
                }

                if (state != null)
                {
                    gpDto.StateName = state.Statenode;
                }
            }

            var paginatedResponse = new PaginatedResponseDto<LocationGpDto>
            {
                Data = gpDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<LocationGpDto>>.SuccessResponse(paginatedResponse, "GPs retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GPs for block ID {BlockId} with pagination", blockId);
            return ApiResponseDto<PaginatedResponseDto<LocationGpDto>>.ErrorResponse($"An error occurred while retrieving GPs for block ID {blockId}", 500);
        }
    }

    public Task<ApiResponseDto<LocationGpDto>> GetGpByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<ApiResponseDto<LocationGpDto>> CreateGpAsync(CreateLocationGpDto createDto)
    {
        try
        {
            // Validate input
            if (createDto == null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("Create data cannot be null", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.GpName))
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("GP name is required", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.GpCode))
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("GP code is required", 400);
            }

            if (createDto.BlockId <= 0)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("Valid Block ID is required", 400);
            }

            // Check if block exists and get district/state IDs
            var block = await _unitOfWork.Repository<Locationblock>()
                .GetByConditionAsync(b => b.Blockid == createDto.BlockId);

            if (block == null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("Block not found", 404);
            }

            // Get district to get state ID
            var district = await _unitOfWork.Repository<Locationdistrict>()
                .GetByConditionAsync(d => d.Districtid == block.Districtid);

            if (district == null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("District not found for this block", 404);
            }

            // Check if GP code already exists
            var existingGp = await _unitOfWork.Repository<Locationgp>()
                .GetByConditionAsync(g => g.Villagecode == createDto.GpCode);

            if (existingGp != null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("GP code already exists", 409);
            }

            // Map DTO to entity
            var newGp = _mapper.Map<Locationgp>(createDto);

            // Add to repository
            await _unitOfWork.Repository<Locationgp>().AddAsync(newGp);
            await _unitOfWork.SaveChangesAsync();

            // Handle translations - save to ML table
            await SaveGpTranslationsAsync(newGp.Villageid, createDto.BlockId, block.Districtid, district.Stateid, createDto.Translations, createDto.GpName);

            // Map back to DTO
            var resultDto = _mapper.Map<LocationGpDto>(newGp);

            return ApiResponseDto<LocationGpDto>.SuccessResponse(resultDto, "GP created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating GP: {GpName}", createDto?.GpName);
            return ApiResponseDto<LocationGpDto>.ErrorResponse("An error occurred while creating the GP", 500);
        }
    }

    public async Task<ApiResponseDto<LocationGpDto>> UpdateGpAsync(int id, UpdateLocationGpDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("Valid GP ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingGp = await _unitOfWork.Repository<Locationgp>()
                .GetByConditionAsync(g => g.Villageid == id);

            if (existingGp == null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("GP not found", 404);
            }

            // Check if GP code already exists (if provided and different)
            if (!string.IsNullOrWhiteSpace(updateDto.GpCode) && updateDto.GpCode != existingGp.Villagecode)
            {
                var duplicateGp = await _unitOfWork.Repository<Locationgp>()
                    .GetByConditionAsync(g => g.Villagecode == updateDto.GpCode);

                if (duplicateGp != null)
                {
                    return ApiResponseDto<LocationGpDto>.ErrorResponse("GP code already exists", 409);
                }
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.GpName))
            {
                existingGp.Villagename = updateDto.GpName;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.GpCode))
            {
                existingGp.Villagecode = updateDto.GpCode;
            }

            if (updateDto.BlockId.HasValue)
            {
                existingGp.Blockid = updateDto.BlockId.Value;
            }

            if (updateDto.IsActive.HasValue)
            {
                existingGp.Isactive = updateDto.IsActive.Value;
            }

            _unitOfWork.Repository<Locationgp>().Update(existingGp);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationGpDto>(existingGp);

            return ApiResponseDto<LocationGpDto>.SuccessResponse(resultDto, "GP updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating GP with ID {GpId}", id);
            return ApiResponseDto<LocationGpDto>.ErrorResponse("An error occurred while updating the GP", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteGpAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<bool>.ErrorResponse("Valid GP ID is required", 400);
            }

            var gp = await _unitOfWork.Repository<Locationgp>()
                .GetByConditionAsync(g => g.Villageid == id);

            if (gp == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("GP not found", 404);
            }

            // Delete related translations first
            var translations = await _unitOfWork.Repository<Locationgpml>()
                .GetAllByConditionAsync(t => t.Villageid == id);

            if (translations.Any())
            {
                _unitOfWork.Repository<Locationgpml>().DeleteRange(translations);
            }

            // Delete the main GP
            _unitOfWork.Repository<Locationgp>().Delete(gp);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "GP deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting GP with ID {GpId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the GP", 500);
        }
    }

    // Helper methods for handling ML translations
    private async Task SaveStateTranslationsAsync(int stateId, List<LocationStateTranslationDto> translations, string defaultStateName)
    {
        // Remove existing translations
        var existingTranslations = await _unitOfWork.Repository<Locationstatesml>()
            .GetAllByConditionAsync(t => t.Stateid == stateId);

        if (existingTranslations.Any())
        {
            _unitOfWork.Repository<Locationstatesml>().DeleteRange(existingTranslations);
        }

        // Add default language translation if not provided
        bool hasDefaultLang = translations.Any(t => t.LanguageCode == DefaultLanguageCode);
        if (!hasDefaultLang)
        {
            var defaultTranslation = new Locationstatesml
            {
                Stateid = stateId,
                Languagecode = DefaultLanguageCode,
                Statename = defaultStateName
            };
            await _unitOfWork.Repository<Locationstatesml>().AddAsync(defaultTranslation);
        }

        // Add provided translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<Locationstatesml>(translationDto);
            translation.Stateid = stateId;
            await _unitOfWork.Repository<Locationstatesml>().AddAsync(translation);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task SaveDistrictTranslationsAsync(int districtId, int stateId, List<LocationDistrictTranslationDto> translations, string defaultDistrictName)
    {
        // Remove existing translations
        var existingTranslations = await _unitOfWork.Repository<Locationdistrictsml>()
            .GetAllByConditionAsync(t => t.Districtid == districtId);

        if (existingTranslations.Any())
        {
            _unitOfWork.Repository<Locationdistrictsml>().DeleteRange(existingTranslations);
        }

        // Add default language translation if not provided
        bool hasDefaultLang = translations.Any(t => t.LanguageCode == DefaultLanguageCode);
        if (!hasDefaultLang)
        {
            var defaultTranslation = new Locationdistrictsml
            {
                Districtid = districtId,
                Stateid = stateId,
                Languagecode = DefaultLanguageCode,
                Districtname = defaultDistrictName
            };
            await _unitOfWork.Repository<Locationdistrictsml>().AddAsync(defaultTranslation);
        }

        // Add provided translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<Locationdistrictsml>(translationDto);
            translation.Districtid = districtId;
            translation.Stateid = stateId;
            await _unitOfWork.Repository<Locationdistrictsml>().AddAsync(translation);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task SaveBlockTranslationsAsync(int blockId, int districtId, int stateId, List<LocationBlockTranslationDto> translations, string defaultBlockName)
    {
        // Remove existing translations
        var existingTranslations = await _unitOfWork.Repository<Locationblocksml>()
            .GetAllByConditionAsync(t => t.Blockid == blockId);

        if (existingTranslations.Any())
        {
            _unitOfWork.Repository<Locationblocksml>().DeleteRange(existingTranslations);
        }

        // Add default language translation if not provided
        bool hasDefaultLang = translations.Any(t => t.LanguageCode == DefaultLanguageCode);
        if (!hasDefaultLang)
        {
            var defaultTranslation = new Locationblocksml
            {
                Blockid = blockId,
                Districtid = districtId,
                Stateid = stateId,
                Languagecode = DefaultLanguageCode,
                Blockname = defaultBlockName
            };
            await _unitOfWork.Repository<Locationblocksml>().AddAsync(defaultTranslation);
        }

        // Add provided translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<Locationblocksml>(translationDto);
            translation.Blockid = blockId;
            translation.Districtid = districtId;
            translation.Stateid = stateId;
            await _unitOfWork.Repository<Locationblocksml>().AddAsync(translation);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task SaveGpTranslationsAsync(int gpId, int blockId, int districtId, int stateId, List<LocationGpTranslationDto> translations, string defaultGpName)
    {
        // Remove existing translations
        var existingTranslations = await _unitOfWork.Repository<Locationgpml>()
            .GetAllByConditionAsync(t => t.Villageid == gpId);

        if (existingTranslations.Any())
        {
            _unitOfWork.Repository<Locationgpml>().DeleteRange(existingTranslations);
        }

        // Add default language translation if not provided
        bool hasDefaultLang = translations.Any(t => t.LanguageCode == DefaultLanguageCode);
        if (!hasDefaultLang)
        {
            var defaultTranslation = new Locationgpml
            {
                Villageid = gpId,
                Blockid = blockId,
                Districtid = districtId,
                Stateid = stateId,
                Languagecode = DefaultLanguageCode,
                Villagename = defaultGpName
            };
            await _unitOfWork.Repository<Locationgpml>().AddAsync(defaultTranslation);
        }

        // Add provided translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<Locationgpml>(translationDto);
            translation.Villageid = gpId;
            translation.Blockid = blockId;
            translation.Districtid = districtId;
            translation.Stateid = stateId;
            await _unitOfWork.Repository<Locationgpml>().AddAsync(translation);
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
