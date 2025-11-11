using AutoMapper;
using ChildCreches.Data;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Services;

public class LocationService : BaseService<LocationState, LocationStateDto, CreateLocationStateDto, UpdateLocationStateDto>, ILocationService
{
    private readonly IUnitOfWork _unitOfWork;

    // Default language code - you can make this configurable
    private const int DefaultLanguageCode = 1; // English

    public LocationService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<LocationService> logger)
        : base(unitOfWork.Repository<LocationState>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<IEnumerable<LocationStateDto>>> GetStatesAsync()
    {
        return await base.GetAllAsync();
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationStateDto>>> GetStatesAsync(PaginationDto pagination)
    {
        return await base.GetAllPaginatedAsync(pagination);
    }

    public async Task<ApiResponseDto<LocationStateDto>> GetStateByIdAsync(int id)
    {
        if (id <= 0)
        {
            return ApiResponseDto<LocationStateDto>.ErrorResponse("Valid State ID is required", 400);
        }
        return await base.GetByIdAsync(id);
    }

    //public async Task<ApiResponseDto<LocationStateDto>> CreateStateAsync(CreateLocationStateDto createDto)
    //{
    //    try
    //    {
    //        // Validate input
    //        if (createDto == null)
    //        {
    //            return ApiResponseDto<LocationStateDto>.ErrorResponse("Create data cannot be null", 400);
    //        }

    //        if (string.IsNullOrWhiteSpace(createDto.StateName))
    //        {
    //            return ApiResponseDto<LocationStateDto>.ErrorResponse("State name is required", 400);
    //        }

    //        if (string.IsNullOrWhiteSpace(createDto.StateCode))
    //        {
    //            return ApiResponseDto<LocationStateDto>.ErrorResponse("State code is required", 400);
    //        }

    //        // Check if state code already exists
    //        var existingState = await _unitOfWork.Repository<LocationState>()
    //            .GetByConditionAsync(s => s.StateCode == createDto.StateCode);

    //        if (existingState != null)
    //        {
    //            return ApiResponseDto<LocationStateDto>.ErrorResponse("State code already exists", 409);
    //        }

    //        // Map DTO to entity
    //        var newState = _mapper.Map<LocationState>(createDto);
            
    //        // Add to repository
    //        await _unitOfWork.Repository<LocationState>().AddAsync(newState);
            
    //        // Handle translations - save to ML table
    //        var safeTranslations = createDto.Translations ?? new List<LocationStateTranslationDto>();
    //        await SaveStateTranslationsAsync(newState.StateId, safeTranslations, createDto.StateName);

    //        // Save all changes including translations
    //        await _unitOfWork.SaveChangesAsync();

    //        // Map back to DTO
    //        var resultDto = _mapper.Map<LocationStateDto>(newState);
    //        return ApiResponseDto<LocationStateDto>.SuccessResponse(resultDto, "State created successfully", 201);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Error creating state: {StateName}. Full exception: {Exception}", createDto?.StateName, ex.ToString());
    //        return ApiResponseDto<LocationStateDto>.ErrorResponse($"An error occurred while creating the state: {ex.Message}", 500);
    //    }
    //}

    public async Task<ApiResponseDto<LocationStateDto>> CreateStateAsync(CreateLocationStateDto createDto)
    {
        try
        {
            // 1?? Validate input
            if (createDto == null)
                return ApiResponseDto<LocationStateDto>.ErrorResponse("Create data cannot be null", 400);

            if (string.IsNullOrWhiteSpace(createDto.StateName))
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State name is required", 400);

            if (string.IsNullOrWhiteSpace(createDto.StateCode))
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State code is required", 400);

            // 2?? Check for existing state
            var existingState = await _unitOfWork.Repository<LocationState>()
                .GetByConditionAsync(s => s.StateCode == createDto.StateCode);

            if (existingState != null)
                return ApiResponseDto<LocationStateDto>.ErrorResponse("State code already exists", 409);

            // 3?? Map and insert the main state
            var newState = _mapper.Map<LocationState>(createDto);
            await _unitOfWork.Repository<LocationState>().AddAsync(newState);

            // ?? Save once here to get generated StateId
            await _unitOfWork.SaveChangesAsync();

            // 4?? Now handle translations using the newly generated StateId
            var safeTranslations = createDto.Translations ?? new List<LocationStateTranslationDto>();
            await SaveStateTranslationsAsync(newState.StateId, safeTranslations, createDto.StateName);

            // 5?? Save translations
            await _unitOfWork.SaveChangesAsync();

            // 6?? Map and return result
            var resultDto = _mapper.Map<LocationStateDto>(newState);
            return ApiResponseDto<LocationStateDto>.SuccessResponse(resultDto, "State created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating state: {StateName}. Full exception: {Exception}", createDto?.StateName, ex.ToString());
            return ApiResponseDto<LocationStateDto>.ErrorResponse($"An error occurred while creating the state: {ex.Message}", 500);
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

            // Check if state code already exists (if provided and different)
            if (!string.IsNullOrWhiteSpace(updateDto.StateCode))
            {
                var existingState = await _unitOfWork.Repository<LocationState>()
                    .GetByConditionAsync(s => s.StateId == id);

                if (existingState != null && updateDto.StateCode != existingState.StateCode)
                {
                    var duplicateState = await _unitOfWork.Repository<LocationState>()
                        .GetByConditionAsync(s => s.StateCode == updateDto.StateCode);

                    if (duplicateState != null)
                    {
                        return ApiResponseDto<LocationStateDto>.ErrorResponse("State code already exists", 409);
                    }
                }
            }

            var result = await base.UpdateAsync(id, updateDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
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

            // Delete related translations first
            var translations = await _unitOfWork.Repository<LocationStatesMl>()
                .GetAllByConditionAsync(t => t.StateId == id);

            if (translations.Any())
            {
                _unitOfWork.Repository<LocationStatesMl>().DeleteRange(translations);
            }

            var result = await base.DeleteAsync(id);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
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
            var districts = await _unitOfWork.Repository<LocationDistrict>()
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
            var districts = await _unitOfWork.Repository<LocationDistrict>()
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

    public async Task<ApiResponseDto<IEnumerable<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int StateId)
    {
        try
        {
            if (StateId <= 0)
            {
                return ApiResponseDto<IEnumerable<LocationDistrictDto>>.ErrorResponse("Valid State ID is required", 400);
            }

            // Get districts for the state
            var districts = await _unitOfWork.Repository<LocationDistrict>()
                .GetAllByConditionAsync(d => d.StateId == StateId);

            if (!districts.Any())
            {
                var emptyDistrictDtos = new List<LocationDistrictDto>();
                return ApiResponseDto<IEnumerable<LocationDistrictDto>>.SuccessResponse(emptyDistrictDtos, "No districts found for this state");
            }

            // Get state information
            var state = await _unitOfWork.Repository<LocationState>()
                .GetByConditionAsync(s => s.StateId == StateId);

            // Map districts to DTOs
            var districtDtos = _mapper.Map<IEnumerable<LocationDistrictDto>>(districts).ToList();

            // Populate state information for each district
            foreach (var districtDto in districtDtos)
            {
                if (state != null)
                {
                    districtDto.StateName = state.StateName;
                }
            }

            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.SuccessResponse(districtDtos, "Districts retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving districts for state ID {StateId}", StateId);
            return ApiResponseDto<IEnumerable<LocationDistrictDto>>.ErrorResponse($"An error occurred while retrieving districts for state ID {StateId}", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>> GetDistrictsByStateIdAsync(int StateId, PaginationDto pagination)
    {
        try
        {
            if (StateId <= 0)
            {
                return ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>.ErrorResponse("Valid State ID is required", 400);
            }

            // Get districts for the state
            var districts = await _unitOfWork.Repository<LocationDistrict>()
                .GetAllByConditionAsync(d => d.StateId == StateId);

            // Get state information
            var state = await _unitOfWork.Repository<LocationState>()
                .GetByConditionAsync(s => s.StateId == StateId);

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
                    districtDto.StateName = state.StateName;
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
            _logger.LogError(ex, "Error retrieving districts for state ID {StateId} with pagination", StateId);
            return ApiResponseDto<PaginatedResponseDto<LocationDistrictDto>>.ErrorResponse($"An error occurred while retrieving districts for state ID {StateId}", 500);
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

            var district = await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == id);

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
            var state = await _unitOfWork.Repository<LocationState>()
                .GetByConditionAsync(s => s.StateId == createDto.StateId);

            if (state == null)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("State not found", 404);
            }

            // Check if district code already exists
            var existingDistrict = await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictCode == createDto.DistrictCode);

            if (existingDistrict != null)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District code already exists", 409);
            }

            // Map DTO to entity
            var newDistrict = _mapper.Map<LocationDistrict>(createDto);

            // Add to repository
            await _unitOfWork.Repository<LocationDistrict>().AddAsync(newDistrict);

            // Handle translations - save to ML table
            await SaveDistrictTranslationsAsync(newDistrict.DistrictId, createDto.StateId, createDto.Translations, createDto.DistrictName);

            // Save all changes including translations
            await _unitOfWork.SaveChangesAsync();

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

            var existingDistrict = await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == id);

            if (existingDistrict == null)
            {
                return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District not found", 404);
            }

            // Check if district code already exists (if provided and different)
            if (!string.IsNullOrWhiteSpace(updateDto.DistrictCode) && updateDto.DistrictCode != existingDistrict.DistrictCode)
            {
                var duplicateDistrict = await _unitOfWork.Repository<LocationDistrict>()
                    .GetByConditionAsync(d => d.DistrictCode == updateDto.DistrictCode);

                if (duplicateDistrict != null)
                {
                    return ApiResponseDto<LocationDistrictDto>.ErrorResponse("District code already exists", 409);
                }
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.DistrictName))
            {
                existingDistrict.DistrictName = updateDto.DistrictName;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.DistrictCode))
            {
                existingDistrict.DistrictCode = updateDto.DistrictCode;
            }

            if (updateDto.StateId.HasValue)
            {
                existingDistrict.StateId = updateDto.StateId.Value;
            }

            if (updateDto.IsActive.HasValue)
            {
                existingDistrict.IsActive = updateDto.IsActive.Value;
            }

            _unitOfWork.Repository<LocationDistrict>().Update(existingDistrict);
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

            var district = await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == id);

            if (district == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("District not found", 404);
            }

            // Delete related translations first
            var translations = await _unitOfWork.Repository<LocationDistrictsMl>()
                .GetAllByConditionAsync(t => t.DistrictId == id);

            if (translations.Any())
            {
                _unitOfWork.Repository<LocationDistrictsMl>().DeleteRange(translations);
            }

            // Delete the main district
            _unitOfWork.Repository<LocationDistrict>().Delete(district);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "District deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting district with ID {DistrictId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the district", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksAsync()
    {
        try
        {
            var blocks = await _unitOfWork.Repository<LocationBlock>()
                .GetAllWithIncludeAsync(q => q.Include(b => b.District)
                    .ThenInclude(d => d.State));

            if (blocks == null || !blocks.Any())
            {
                var emptyBlockDtos = new List<LocationBlockDto>();
                return ApiResponseDto<IEnumerable<LocationBlockDto>>.SuccessResponse(emptyBlockDtos, "No blocks found");
            }

            // Map blocks to DTOs
            var blockDtos = _mapper.Map<IEnumerable<LocationBlockDto>>(blocks).ToList();

            // Populate district and state information for each block
            foreach (var blockDto in blockDtos)
            {
                var block = blocks.FirstOrDefault(b => b.BlockId == blockDto.BlockId);
                if (block?.District != null)
                {
                    blockDto.DistrictName = block.District.DistrictName;
                    blockDto.StateId = block.District.StateId;
                    blockDto.StateName = block.District.State?.StateName;
                }
            }

            return ApiResponseDto<IEnumerable<LocationBlockDto>>.SuccessResponse(blockDtos, "Blocks retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all blocks");
            return ApiResponseDto<IEnumerable<LocationBlockDto>>.ErrorResponse("An error occurred while retrieving blocks", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>> GetBlocksAsync(PaginationDto pagination)
    {
        try
        {
            var blocks = await _unitOfWork.Repository<LocationBlock>()
                .GetAllWithIncludeAsync(q => q.Include(b => b.District)
                    .ThenInclude(d => d.State));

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
                var block = paginatedBlocks.FirstOrDefault(b => b.BlockId == blockDto.BlockId);
                if (block?.District != null)
                {
                    blockDto.DistrictName = block.District.DistrictName;
                    blockDto.StateId = block.District.StateId;
                    blockDto.StateName = block.District.State?.StateName;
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
            _logger.LogError(ex, "Error retrieving paginated blocks");
            return ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>.ErrorResponse("An error occurred while retrieving blocks", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int DistrictId)
    {
        try
        {
            if (DistrictId <= 0)
            {
                return ApiResponseDto<IEnumerable<LocationBlockDto>>.ErrorResponse("Valid District ID is required", 400);
            }

            // Get blocks for the district
            var blocks = await _unitOfWork.Repository<LocationBlock>()
                .GetAllByConditionAsync(b => b.DistrictId == DistrictId);

            if (!blocks.Any())
            {
                var emptyBlockDtos = new List<LocationBlockDto>();
                return ApiResponseDto<IEnumerable<LocationBlockDto>>.SuccessResponse(emptyBlockDtos, "No blocks found for this district");
            }

            // Get district information to get state details
            var district = await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == DistrictId);

            // Get state information
            var state = district != null ? await _unitOfWork.Repository<LocationState>()
                .GetByConditionAsync(s => s.StateId == district.StateId) : null;

            // Map blocks to DTOs
            var blockDtos = _mapper.Map<IEnumerable<LocationBlockDto>>(blocks).ToList();

            // Populate district and state information for each block
            foreach (var blockDto in blockDtos)
            {
                if (district != null)
                {
                    blockDto.DistrictName = district.DistrictName;
                    blockDto.StateId = district.StateId;
                }

                if (state != null)
                {
                    blockDto.StateName = state.StateName;
                }
            }

            return ApiResponseDto<IEnumerable<LocationBlockDto>>.SuccessResponse(blockDtos, "Blocks retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving blocks for district ID {DistrictId}", DistrictId);
            return ApiResponseDto<IEnumerable<LocationBlockDto>>.ErrorResponse($"An error occurred while retrieving blocks for district ID {DistrictId}", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>> GetBlocksByDistrictIdAsync(int DistrictId, PaginationDto pagination)
    {
        try
        {
            if (DistrictId <= 0)
            {
                return ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>.ErrorResponse("Valid District ID is required", 400);
            }

            // Get blocks for the district
            var blocks = await _unitOfWork.Repository<LocationBlock>()
                .GetAllByConditionAsync(b => b.DistrictId == DistrictId);

            // Get district information to get state details
            var district = await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == DistrictId);

            // Get state information
            var state = district != null ? await _unitOfWork.Repository<LocationState>()
                .GetByConditionAsync(s => s.StateId == district.StateId) : null;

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
                    blockDto.DistrictName = district.DistrictName;
                    blockDto.StateId = district.StateId;
                }

                if (state != null)
                {
                    blockDto.StateName = state.StateName;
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
            _logger.LogError(ex, "Error retrieving blocks for district ID {DistrictId} with pagination", DistrictId);
            return ApiResponseDto<PaginatedResponseDto<LocationBlockDto>>.ErrorResponse($"An error occurred while retrieving blocks for district ID {DistrictId}", 500);
        }
    }

    public async Task<ApiResponseDto<LocationBlockDto>> GetBlockByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Valid Block ID is required", 400);
            }

            var block = await _unitOfWork.Repository<LocationBlock>()
                .GetByConditionAsync(b => b.BlockId == id, q => q.Include(b => b.District)
                    .ThenInclude(d => d.State));

            if (block == null)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block not found", 404);
            }

            var blockDto = _mapper.Map<LocationBlockDto>(block);

            // Populate district and state information
            if (block.District != null)
            {
                blockDto.DistrictName = block.District.DistrictName;
                blockDto.StateId = block.District.StateId;
                blockDto.StateName = block.District.State?.StateName;
            }

            return ApiResponseDto<LocationBlockDto>.SuccessResponse(blockDto, "Block retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving block with ID {BlockId}", id);
            return ApiResponseDto<LocationBlockDto>.ErrorResponse("An error occurred while retrieving the block", 500);
        }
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
            var district = await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == createDto.DistrictId);

            if (district == null)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("District not found", 404);
            }

            // Check if block code already exists
            var existingBlock = await _unitOfWork.Repository<LocationBlock>()
                .GetByConditionAsync(b => b.BlockCode == createDto.BlockCode);

            if (existingBlock != null)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block code already exists", 409);
            }

            // Map DTO to entity
            var newBlock = _mapper.Map<LocationBlock>(createDto);

            // Add to repository
            await _unitOfWork.Repository<LocationBlock>().AddAsync(newBlock);
            await _unitOfWork.SaveChangesAsync();

            // Handle translations - save to ML table
            await SaveBlockTranslationsAsync(newBlock.BlockId, createDto.DistrictId, district.StateId, createDto.Translations, createDto.BlockName);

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

            var existingBlock = await _unitOfWork.Repository<LocationBlock>()
                .GetByConditionAsync(b => b.BlockId == id);

            if (existingBlock == null)
            {
                return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block not found", 404);
            }

            // Check if block code already exists (if provided and different)
            if (!string.IsNullOrWhiteSpace(updateDto.BlockCode) && updateDto.BlockCode != existingBlock.BlockCode)
            {
                var duplicateBlock = await _unitOfWork.Repository<LocationBlock>()
                    .GetByConditionAsync(b => b.BlockCode == updateDto.BlockCode);

                if (duplicateBlock != null)
                {
                    return ApiResponseDto<LocationBlockDto>.ErrorResponse("Block code already exists", 409);
                }
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.BlockName))
            {
                existingBlock.BlockName = updateDto.BlockName;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.BlockCode))
            {
                existingBlock.BlockCode = updateDto.BlockCode;
            }

            if (updateDto.DistrictId.HasValue)
            {
                existingBlock.DistrictId = updateDto.DistrictId.Value;
            }

            if (updateDto.IsActive.HasValue)
            {
                existingBlock.IsActive = updateDto.IsActive.Value;
            }

            _unitOfWork.Repository<LocationBlock>().Update(existingBlock);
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

            var block = await _unitOfWork.Repository<LocationBlock>()
                .GetByConditionAsync(b => b.BlockId == id);

            if (block == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Block not found", 404);
            }

            // Delete related translations first
            var translations = await _unitOfWork.Repository<LocationBlocksMl>()
                .GetAllByConditionAsync(t => t.BlockId == id);

            if (translations.Any())
            {
                _unitOfWork.Repository<LocationBlocksMl>().DeleteRange(translations);
            }

            // Delete the main block
            _unitOfWork.Repository<LocationBlock>().Delete(block);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Block deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting block with ID {BlockId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the block", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsAsync()
    {
        try
        {
            var gps = await _unitOfWork.Repository<LocationGp>()
                .GetAllWithIncludeAsync(q => q.Include(g => g.Block)
                    .ThenInclude(b => b.District)
                    .ThenInclude(d => d.State));

            if (gps == null || !gps.Any())
            {
                var emptyGpDtos = new List<LocationGpDto>();
                return ApiResponseDto<IEnumerable<LocationGpDto>>.SuccessResponse(emptyGpDtos, "No GPs found");
            }

            // Map GPs to DTOs
            var gpDtos = _mapper.Map<IEnumerable<LocationGpDto>>(gps).ToList();

            // Populate block, district and state information for each GP
            foreach (var gpDto in gpDtos)
            {
                var gp = gps.FirstOrDefault(g => g.GpId == gpDto.GpId);
                if (gp?.Block != null)
                {
                    gpDto.BlockName = gp.Block.BlockName;
                    gpDto.DistrictId = gp.Block.DistrictId;
                    gpDto.DistrictName = gp.Block.District?.DistrictName;
                    gpDto.StateId = gp.Block.District?.StateId;
                    gpDto.StateName = gp.Block.District?.State?.StateName;
                }
            }

            return ApiResponseDto<IEnumerable<LocationGpDto>>.SuccessResponse(gpDtos, "GPs retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all GPs");
            return ApiResponseDto<IEnumerable<LocationGpDto>>.ErrorResponse("An error occurred while retrieving GPs", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>> GetGpsAsync(PaginationDto pagination)
    {
        try
        {
            var gps = await _unitOfWork.Repository<LocationGp>()
                .GetAllWithIncludeAsync(q => q.Include(g => g.Block)
                    .ThenInclude(b => b.District)
                    .ThenInclude(d => d.State));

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
                var gp = paginatedGps.FirstOrDefault(g => g.GpId == gpDto.GpId);
                if (gp?.Block != null)
                {
                    gpDto.BlockName = gp.Block.BlockName;
                    gpDto.DistrictId = gp.Block.DistrictId;
                    gpDto.DistrictName = gp.Block.District?.DistrictName;
                    gpDto.StateId = gp.Block.District?.StateId;
                    gpDto.StateName = gp.Block.District?.State?.StateName;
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
            _logger.LogError(ex, "Error retrieving paginated GPs");
            return ApiResponseDto<PaginatedResponseDto<LocationGpDto>>.ErrorResponse("An error occurred while retrieving GPs", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationGpDto>>> GetGpsByBlockIdAsync(int BlockId)
    {
        try
        {
            if (BlockId <= 0)
            {
                return ApiResponseDto<IEnumerable<LocationGpDto>>.ErrorResponse("Valid Block ID is required", 400);
            }

            // Get GPs for the block
            var gps = await _unitOfWork.Repository<LocationGp>()
                .GetAllByConditionAsync(g => g.BlockId == BlockId);

            if (!gps.Any())
            {
                var emptyGpDtos = new List<LocationGpDto>();
                return ApiResponseDto<IEnumerable<LocationGpDto>>.SuccessResponse(emptyGpDtos, "No GPs found for this block");
            }

            // Get block information to get district details
            var block = await _unitOfWork.Repository<LocationBlock>()
                .GetByConditionAsync(b => b.BlockId == BlockId);

            // Get district information to get state details
            var district = block != null ? await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == block.DistrictId) : null;

            // Get state information
            var state = district != null ? await _unitOfWork.Repository<LocationState>()
                .GetByConditionAsync(s => s.StateId == district.StateId) : null;

            // Map GPs to DTOs
            var gpDtos = _mapper.Map<IEnumerable<LocationGpDto>>(gps).ToList();

            // Populate block, district and state information for each GP
            foreach (var gpDto in gpDtos)
            {
                if (block != null)
                {
                    gpDto.BlockName = block.BlockName;
                    gpDto.DistrictId = block.DistrictId;
                }

                if (district != null)
                {
                    gpDto.DistrictName = district.DistrictName;
                    gpDto.StateId = district.StateId;
                }

                if (state != null)
                {
                    gpDto.StateName = state.StateName;
                }
            }

            return ApiResponseDto<IEnumerable<LocationGpDto>>.SuccessResponse(gpDtos, "GPs retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GPs for block ID {BlockId}", BlockId);
            return ApiResponseDto<IEnumerable<LocationGpDto>>.ErrorResponse($"An error occurred while retrieving GPs for block ID {BlockId}", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationGpDto>>> GetGpsByBlockIdAsync(int BlockId, PaginationDto pagination)
    {
        try
        {
            if (BlockId <= 0)
            {
                return ApiResponseDto<PaginatedResponseDto<LocationGpDto>>.ErrorResponse("Valid Block ID is required", 400);
            }

            // Get GPs for the block
            var gps = await _unitOfWork.Repository<LocationGp>()
                .GetAllByConditionAsync(g => g.BlockId == BlockId);

            // Get block information to get district details
            var block = await _unitOfWork.Repository<LocationBlock>()
                .GetByConditionAsync(b => b.BlockId == BlockId);

            // Get district information to get state details
            var district = block != null ? await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == block.DistrictId) : null;

            // Get state information
            var state = district != null ? await _unitOfWork.Repository<LocationState>()
                .GetByConditionAsync(s => s.StateId == district.StateId) : null;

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
                    gpDto.BlockName = block.BlockName;
                    gpDto.DistrictId = block.DistrictId;
                }

                if (district != null)
                {
                    gpDto.DistrictName = district.DistrictName;
                    gpDto.StateId = district.StateId;
                }

                if (state != null)
                {
                    gpDto.StateName = state.StateName;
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
            _logger.LogError(ex, "Error retrieving GPs for block ID {BlockId} with pagination", BlockId);
            return ApiResponseDto<PaginatedResponseDto<LocationGpDto>>.ErrorResponse($"An error occurred while retrieving GPs for block ID {BlockId}", 500);
        }
    }

    public async Task<ApiResponseDto<LocationGpDto>> GetGpByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("Valid GP ID is required", 400);
            }

            var gp = await _unitOfWork.Repository<LocationGp>()
                .GetByConditionAsync(g => g.GpId == id, q => q.Include(g => g.Block)
                    .ThenInclude(b => b.District)
                    .ThenInclude(d => d.State));

            if (gp == null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("GP not found", 404);
            }

            // Map GP to DTO
            var gpDto = _mapper.Map<LocationGpDto>(gp);

            // Populate block, district and state information
            if (gp.Block != null)
            {
                gpDto.BlockName = gp.Block.BlockName;
                gpDto.DistrictId = gp.Block.DistrictId;
                gpDto.DistrictName = gp.Block.District?.DistrictName;
                gpDto.StateId = gp.Block.District?.StateId;
                gpDto.StateName = gp.Block.District?.State?.StateName;
            }

            return ApiResponseDto<LocationGpDto>.SuccessResponse(gpDto, "GP retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GP with ID {GpId}", id);
            return ApiResponseDto<LocationGpDto>.ErrorResponse("An error occurred while retrieving the GP", 500);
        }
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
            var block = await _unitOfWork.Repository<LocationBlock>()
                .GetByConditionAsync(b => b.BlockId == createDto.BlockId);

            if (block == null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("Block not found", 404);
            }

            // Get district to get state ID
            var district = await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == block.DistrictId);

            if (district == null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("District not found for this block", 404);
            }

            // Check if GP code already exists
            var existingGp = await _unitOfWork.Repository<LocationGp>()
                .GetByConditionAsync(g => g.GpCode == createDto.GpCode);

            if (existingGp != null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("GP code already exists", 409);
            }

            // Map DTO to entity
            var newGp = _mapper.Map<LocationGp>(createDto);

            // Add to repository
            await _unitOfWork.Repository<LocationGp>().AddAsync(newGp);
            await _unitOfWork.SaveChangesAsync();

            // Handle translations - save to ML table
            await SaveGpTranslationsAsync(newGp.GpId, createDto.BlockId, block.DistrictId, district.StateId, createDto.Translations, createDto.GpName);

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

            var existingGp = await _unitOfWork.Repository<LocationGp>()
                .GetByConditionAsync(g => g.GpId == id);

            if (existingGp == null)
            {
                return ApiResponseDto<LocationGpDto>.ErrorResponse("GP not found", 404);
            }

            // Check if GP code already exists (if provided and different)
            if (!string.IsNullOrWhiteSpace(updateDto.GpCode) && updateDto.GpCode != existingGp.GpCode)
            {
                var duplicateGp = await _unitOfWork.Repository<LocationGp>()
                    .GetByConditionAsync(g => g.GpCode == updateDto.GpCode);

                if (duplicateGp != null)
                {
                    return ApiResponseDto<LocationGpDto>.ErrorResponse("GP code already exists", 409);
                }
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.GpName))
            {
                existingGp.GpName = updateDto.GpName;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.GpCode))
            {
                existingGp.GpCode = updateDto.GpCode;
            }

            if (updateDto.BlockId.HasValue)
            {
                existingGp.BlockId = updateDto.BlockId.Value;
            }

            if (updateDto.IsActive.HasValue)
            {
                existingGp.IsActive = updateDto.IsActive.Value;
            }

            _unitOfWork.Repository<LocationGp>().Update(existingGp);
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

            var gp = await _unitOfWork.Repository<LocationGp>()
                .GetByConditionAsync(g => g.GpId == id);

            if (gp == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("GP not found", 404);
            }

            // Delete related translations first
            var translations = await _unitOfWork.Repository<LocationGpMl>()
                .GetAllByConditionAsync(t => t.GpId == id);

            if (translations.Any())
            {
                _unitOfWork.Repository<LocationGpMl>().DeleteRange(translations);
            }

            // Delete the main GP
            _unitOfWork.Repository<LocationGp>().Delete(gp);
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
    private async Task SaveStateTranslationsAsync(int StateId, List<LocationStateTranslationDto> translations, string defaultStateName)
    {
        translations ??= new List<LocationStateTranslationDto>();

        // Remove existing translations
        var existingTranslations = await _unitOfWork.Repository<LocationStatesMl>()
            .GetAllByConditionAsync(t => t.StateId == StateId);

        if (existingTranslations.Any())
        {
            _unitOfWork.Repository<LocationStatesMl>().DeleteRange(existingTranslations);
        }

        // Add default language translation if not provided
        bool hasDefaultLang = translations.Any(t => t.LanguageCode == DefaultLanguageCode);
        if (!hasDefaultLang)
        {
            var defaultTranslation = new LocationStatesMl
            {
                StateId = StateId,
                LanguageCode = DefaultLanguageCode,
                StateName = defaultStateName
            };
            await _unitOfWork.Repository<LocationStatesMl>().AddAsync(defaultTranslation);
        }

        // Add provided translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<LocationStatesMl>(translationDto);
            translation.StateId = StateId;
            await _unitOfWork.Repository<LocationStatesMl>().AddAsync(translation);
        }

        // Note: SaveChangesAsync is called in the main CreateStateAsync method
    }

    private async Task SaveDistrictTranslationsAsync(int DistrictId, int StateId, List<LocationDistrictTranslationDto> translations, string defaultDistrictName)
    {
        // Remove existing translations
        var existingTranslations = await _unitOfWork.Repository<LocationDistrictsMl>()
            .GetAllByConditionAsync(t => t.DistrictId == DistrictId);

        if (existingTranslations.Any())
        {
            _unitOfWork.Repository<LocationDistrictsMl>().DeleteRange(existingTranslations);
        }

        // Add default language translation if not provided
        bool hasDefaultLang = translations.Any(t => t.LanguageCode == DefaultLanguageCode);
        if (!hasDefaultLang)
        {
            var defaultTranslation = new LocationDistrictsMl
            {
                DistrictId = DistrictId,
                StateId = StateId,
                LanguageCode = DefaultLanguageCode,
                DistrictName = defaultDistrictName
            };
            await _unitOfWork.Repository<LocationDistrictsMl>().AddAsync(defaultTranslation);
        }

        // Add provided translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<LocationDistrictsMl>(translationDto);
            translation.DistrictId = DistrictId;
            translation.StateId = StateId;
            await _unitOfWork.Repository<LocationDistrictsMl>().AddAsync(translation);
        }

        // Note: SaveChangesAsync is called in the main method
    }

    private async Task SaveBlockTranslationsAsync(int BlockId, int DistrictId, int? StateId, List<LocationBlockTranslationDto> translations, string defaultBlockName)
    {
        // Remove existing translations
        var existingTranslations = await _unitOfWork.Repository<LocationBlocksMl>()
            .GetAllByConditionAsync(t => t.BlockId == BlockId);

        if (existingTranslations.Any())
        {
            _unitOfWork.Repository<LocationBlocksMl>().DeleteRange(existingTranslations);
        }

        // Add default language translation if not provided
        bool hasDefaultLang = translations.Any(t => t.LanguageCode == DefaultLanguageCode);
        if (!hasDefaultLang)
        {
            var defaultTranslation = new LocationBlocksMl
            {
                BlockId = BlockId,
                DistrictId = DistrictId,
                LanguageCode = DefaultLanguageCode,
                BlockName = defaultBlockName
            };
            await _unitOfWork.Repository<LocationBlocksMl>().AddAsync(defaultTranslation);
        }

        // Add provided translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<LocationBlocksMl>(translationDto);
            translation.BlockId = BlockId;
            translation.DistrictId = DistrictId;
            await _unitOfWork.Repository<LocationBlocksMl>().AddAsync(translation);
        }

        // Note: SaveChangesAsync is called in the main method
    }

    private async Task SaveGpTranslationsAsync(int GpId, int BlockId, int? DistrictId, int? StateId, List<LocationGpTranslationDto> translations, string defaultGpName)
    {
        // Remove existing translations
        var existingTranslations = await _unitOfWork.Repository<LocationGpMl>()
            .GetAllByConditionAsync(t => t.GpId == GpId);

        if (existingTranslations.Any())
        {
            _unitOfWork.Repository<LocationGpMl>().DeleteRange(existingTranslations);
        }

        // Add default language translation if not provided
        bool hasDefaultLang = translations.Any(t => t.LanguageCode == DefaultLanguageCode);
        if (!hasDefaultLang)
        {
            var defaultTranslation = new LocationGpMl
            {
                GpId = GpId,
                BlockId = BlockId,
                LanguageCode = DefaultLanguageCode,
                GpName = defaultGpName
            };
            await _unitOfWork.Repository<LocationGpMl>().AddAsync(defaultTranslation);
        }

        // Add provided translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<LocationGpMl>(translationDto);
            translation.GpId = GpId;
            translation.BlockId = BlockId;
            await _unitOfWork.Repository<LocationGpMl>().AddAsync(translation);
        }

        // Note: SaveChangesAsync is called in the main method
    }

    #region Village Methods

    public async Task<ApiResponseDto<IEnumerable<LocationVillageDto>>> GetVillagesAsync()
    {
        try
        {
            // First, try to get villages without complex includes to isolate the issue
            var villages = await _unitOfWork.Repository<LocationVillage>()
                .GetAllAsync();

            if (villages == null || !villages.Any())
            {
                var emptyVillageDtos = new List<LocationVillageDto>();
                return ApiResponseDto<IEnumerable<LocationVillageDto>>.SuccessResponse(emptyVillageDtos, "No villages found");
            }

            // Map villages to DTOs
            var villageDtos = _mapper.Map<IEnumerable<LocationVillageDto>>(villages).ToList();

            // Populate GP, block, district and state information for each village
            foreach (var villageDto in villageDtos)
            {
                var village = villages.FirstOrDefault(v => v.VillageId == villageDto.VillageId);
                if (village?.GpId != null)
                {
                    // Get GP information separately to avoid complex include issues
                    var gp = await _unitOfWork.Repository<LocationGp>()
                        .GetByConditionAsync(g => g.GpId == village.GpId, q => q.Include(g => g.Block!)
                            .ThenInclude(b => b.District!)
                            .ThenInclude(d => d.State));
                    
                    if (gp != null)
                    {
                        villageDto.GpName = gp.GpName;
                        villageDto.BlockId = gp.BlockId;
                        villageDto.BlockName = gp.Block?.BlockName;
                        villageDto.DistrictId = gp.Block?.DistrictId;
                        villageDto.DistrictName = gp.Block?.District?.DistrictName;
                        villageDto.StateId = gp.Block?.District?.StateId;
                        villageDto.StateName = gp.Block?.District?.State?.StateName;
                    }
                }
            }

            return ApiResponseDto<IEnumerable<LocationVillageDto>>.SuccessResponse(villageDtos, "Villages retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all villages: {Message}", ex.Message);
            return ApiResponseDto<IEnumerable<LocationVillageDto>>.ErrorResponse($"An error occurred while retrieving villages: {ex.Message}", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>> GetVillagesAsync(PaginationDto pagination)
    {
        try
        {
            var villages = await _unitOfWork.Repository<LocationVillage>()
                .GetAllWithIncludeAsync(q => q.Include(v => v.Gp!)
                    .ThenInclude(g => g.Block!)
                    .ThenInclude(b => b.District!)
                    .ThenInclude(d => d.State));

            var totalRecords = villages.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedVillages = villages
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            // Map villages to DTOs
            var villageDtos = _mapper.Map<IEnumerable<LocationVillageDto>>(paginatedVillages).ToList();

            // Populate GP, block, district and state information for each village
            foreach (var villageDto in villageDtos)
            {
                var village = paginatedVillages.FirstOrDefault(v => v.VillageId == villageDto.VillageId);
                if (village?.Gp != null)
                {
                    villageDto.GpName = village.Gp.GpName;
                    villageDto.BlockId = village.Gp.BlockId;
                    villageDto.BlockName = village.Gp.Block?.BlockName;
                    villageDto.DistrictId = village.Gp.Block?.DistrictId;
                    villageDto.DistrictName = village.Gp.Block?.District?.DistrictName;
                    villageDto.StateId = village.Gp.Block?.District?.StateId;
                    villageDto.StateName = village.Gp.Block?.District?.State?.StateName;
                }
            }

            var paginatedResponse = new PaginatedResponseDto<LocationVillageDto>
            {
                Data = villageDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>.SuccessResponse(paginatedResponse, "Villages retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated villages");
            return ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>.ErrorResponse("An error occurred while retrieving villages", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<LocationVillageDto>>> GetVillagesByGpIdAsync(int GpId)
    {
        try
        {
            if (GpId <= 0)
            {
                return ApiResponseDto<IEnumerable<LocationVillageDto>>.ErrorResponse("Valid GP ID is required", 400);
            }

            // Get villages for the GP
            var villages = await _unitOfWork.Repository<LocationVillage>()
                .GetAllByConditionAsync(v => v.GpId == GpId);

            if (villages == null || !villages.Any())
            {
                var emptyVillageDtos = new List<LocationVillageDto>();
                return ApiResponseDto<IEnumerable<LocationVillageDto>>.SuccessResponse(emptyVillageDtos, "No villages found for this GP");
            }

            // Get GP information to get block/district/state details
            var gp = await _unitOfWork.Repository<LocationGp>()
                .GetByConditionAsync(g => g.GpId == GpId, q => q.Include(g => g.Block!)
                    .ThenInclude(b => b.District!)
                    .ThenInclude(d => d.State));

            // Map villages to DTOs
            var villageDtos = _mapper.Map<IEnumerable<LocationVillageDto>>(villages).ToList();

            // Populate GP, block, district and state information for each village
            foreach (var villageDto in villageDtos)
            {
                if (gp != null)
                {
                    villageDto.GpName = gp.GpName;
                    villageDto.BlockId = gp.BlockId;
                    villageDto.BlockName = gp.Block?.BlockName;
                    villageDto.DistrictId = gp.Block?.DistrictId;
                    villageDto.DistrictName = gp.Block?.District?.DistrictName;
                    villageDto.StateId = gp.Block?.District?.StateId;
                    villageDto.StateName = gp.Block?.District?.State?.StateName;
                }
            }

            return ApiResponseDto<IEnumerable<LocationVillageDto>>.SuccessResponse(villageDtos, "Villages retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving villages for GP ID {GpId}", GpId);
            return ApiResponseDto<IEnumerable<LocationVillageDto>>.ErrorResponse($"An error occurred while retrieving villages for GP ID {GpId}", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>> GetVillagesByGpIdAsync(int GpId, PaginationDto pagination)
    {
        try
        {
            if (GpId <= 0)
            {
                return ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>.ErrorResponse("Valid GP ID is required", 400);
            }

            // Get villages for the GP
            var villages = await _unitOfWork.Repository<LocationVillage>()
                .GetAllByConditionAsync(v => v.GpId == GpId);

            // Get GP information to get block/district/state details
            var gp = await _unitOfWork.Repository<LocationGp>()
                .GetByConditionAsync(g => g.GpId == GpId, q => q.Include(g => g.Block!)
                    .ThenInclude(b => b.District!)
                    .ThenInclude(d => d.State));

            var totalRecords = villages.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedVillages = villages
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            // Map villages to DTOs
            var villageDtos = _mapper.Map<IEnumerable<LocationVillageDto>>(paginatedVillages).ToList();

            // Populate GP, block, district and state information for each village
            foreach (var villageDto in villageDtos)
            {
                if (gp != null)
                {
                    villageDto.GpName = gp.GpName;
                    villageDto.BlockId = gp.BlockId;
                    villageDto.BlockName = gp.Block?.BlockName;
                    villageDto.DistrictId = gp.Block?.DistrictId;
                    villageDto.DistrictName = gp.Block?.District?.DistrictName;
                    villageDto.StateId = gp.Block?.District?.StateId;
                    villageDto.StateName = gp.Block?.District?.State?.StateName;
                }
            }

            var paginatedResponse = new PaginatedResponseDto<LocationVillageDto>
            {
                Data = villageDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>.SuccessResponse(paginatedResponse, "Villages retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving villages for GP ID {GpId} with pagination", GpId);
            return ApiResponseDto<PaginatedResponseDto<LocationVillageDto>>.ErrorResponse($"An error occurred while retrieving villages for GP ID {GpId}", 500);
        }
    }

    public async Task<ApiResponseDto<LocationVillageDto>> GetVillageByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Valid Village ID is required", 400);
            }

            var village = await _unitOfWork.Repository<LocationVillage>()
                .GetByConditionAsync(v => v.VillageId == id, q => q.Include(v => v.Gp)
                    .ThenInclude(g => g.Block)
                    .ThenInclude(b => b.District)
                    .ThenInclude(d => d.State));

            if (village == null)
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Village not found", 404);
            }

            // Map village to DTO
            var villageDto = _mapper.Map<LocationVillageDto>(village);

            // Populate GP, block, district and state information
            if (village.Gp != null)
            {
                villageDto.GpName = village.Gp.GpName;
                villageDto.BlockId = village.Gp.BlockId;
                villageDto.BlockName = village.Gp.Block?.BlockName;
                villageDto.DistrictId = village.Gp.Block?.DistrictId;
                villageDto.DistrictName = village.Gp.Block?.District?.DistrictName;
                villageDto.StateId = village.Gp.Block?.District?.StateId;
                villageDto.StateName = village.Gp.Block?.District?.State?.StateName;
            }

            return ApiResponseDto<LocationVillageDto>.SuccessResponse(villageDto, "Village retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving village with ID {VillageId}", id);
            return ApiResponseDto<LocationVillageDto>.ErrorResponse("An error occurred while retrieving the village", 500);
        }
    }

    public async Task<ApiResponseDto<LocationVillageDto>> CreateVillageAsync(CreateLocationVillageDto createDto)
    {
        try
        {
            // Validate input
            if (createDto == null)
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Create data cannot be null", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.VillageName))
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Village name is required", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.VillageCode))
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Village code is required", 400);
            }

            if (createDto.GpId <= 0)
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Valid GP ID is required", 400);
            }

            // Check if GP exists and get block/district/state IDs
            var gp = await _unitOfWork.Repository<LocationGp>()
                .GetByConditionAsync(g => g.GpId == createDto.GpId, q => q.Include(g => g.Block)
                    .ThenInclude(b => b.District)
                    .ThenInclude(d => d.State));

            if (gp == null)
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("GP not found", 404);
            }

            // Check if village code already exists
            var existingVillage = await _unitOfWork.Repository<LocationVillage>()
                .GetByConditionAsync(v => v.VillageCode == createDto.VillageCode);

            if (existingVillage != null)
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Village code already exists", 409);
            }

            // Map DTO to entity
            var newVillage = _mapper.Map<LocationVillage>(createDto);

            // Add to repository
            await _unitOfWork.Repository<LocationVillage>().AddAsync(newVillage);
            await _unitOfWork.SaveChangesAsync();

            // Handle translations - save to ML table
            await SaveVillageTranslationsAsync(newVillage.VillageId, createDto.GpId, gp.BlockId, gp.Block?.DistrictId, gp.Block?.District?.StateId, createDto.Translations, createDto.VillageName);

            // Map back to DTO
            var resultDto = _mapper.Map<LocationVillageDto>(newVillage);

            return ApiResponseDto<LocationVillageDto>.SuccessResponse(resultDto, "Village created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating village: {VillageName}", createDto?.VillageName);
            return ApiResponseDto<LocationVillageDto>.ErrorResponse("An error occurred while creating the village", 500);
        }
    }

    public async Task<ApiResponseDto<LocationVillageDto>> UpdateVillageAsync(int id, UpdateLocationVillageDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Valid Village ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingVillage = await _unitOfWork.Repository<LocationVillage>()
                .GetByConditionAsync(v => v.VillageId == id);

            if (existingVillage == null)
            {
                return ApiResponseDto<LocationVillageDto>.ErrorResponse("Village not found", 404);
            }

            // Check if village code already exists (if provided and different)
            if (!string.IsNullOrWhiteSpace(updateDto.VillageCode) && updateDto.VillageCode != existingVillage.VillageCode)
            {
                var duplicateVillage = await _unitOfWork.Repository<LocationVillage>()
                    .GetByConditionAsync(v => v.VillageCode == updateDto.VillageCode);

                if (duplicateVillage != null)
                {
                    return ApiResponseDto<LocationVillageDto>.ErrorResponse("Village code already exists", 409);
                }
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.VillageName))
            {
                existingVillage.VillageName = updateDto.VillageName;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.VillageCode))
            {
                existingVillage.VillageCode = updateDto.VillageCode;
            }

            if (updateDto.GpId.HasValue)
            {
                existingVillage.GpId = updateDto.GpId.Value;
            }

            if (!string.IsNullOrWhiteSpace(updateDto.PinCode))
            {
                existingVillage.PinCode = updateDto.PinCode;
            }

            if (updateDto.IsActive.HasValue)
            {
                existingVillage.IsActive = updateDto.IsActive.Value;
            }

            if (updateDto.RegionId.HasValue)
            {
                existingVillage.RegionId = updateDto.RegionId.Value;
            }

            _unitOfWork.Repository<LocationVillage>().Update(existingVillage);
            await _unitOfWork.SaveChangesAsync();

            // Handle translations if provided
            if (updateDto.Translations != null && updateDto.Translations.Any())
            {
                await UpdateVillageTranslationsAsync(id, updateDto.Translations);
            }

            // Map back to DTO
            var resultDto = _mapper.Map<LocationVillageDto>(existingVillage);

            return ApiResponseDto<LocationVillageDto>.SuccessResponse(resultDto, "Village updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating village with ID {VillageId}", id);
            return ApiResponseDto<LocationVillageDto>.ErrorResponse("An error occurred while updating the village", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteVillageAsync(int id)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<bool>.ErrorResponse("Valid Village ID is required", 400);
            }

            var village = await _unitOfWork.Repository<LocationVillage>()
                .GetByConditionAsync(v => v.VillageId == id);

            if (village == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Village not found", 404);
            }

            // Soft delete - set IsActive to false
            village.IsActive = false;
            _unitOfWork.Repository<LocationVillage>().Update(village);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Village deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting village with ID {VillageId}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the village", 500);
        }
    }

    private async Task SaveVillageTranslationsAsync(int VillageId, int GpId, int? BlockId, int? DistrictId, int? StateId, List<LocationVillageTranslationDto> translations, string defaultVillageName)
    {
        // Add default language translation if not provided
        bool hasDefaultLang = translations.Any(t => t.LanguageCode == DefaultLanguageCode);
        if (!hasDefaultLang)
        {
            var defaultTranslation = new LocationVillageMl
            {
                VillageId = VillageId,
                LanguageCode = DefaultLanguageCode,
                VillageName = defaultVillageName,
                GpId = GpId,
                BlockId = BlockId
            };
            await _unitOfWork.Repository<LocationVillageMl>().AddAsync(defaultTranslation);
        }

        // Add provided translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<LocationVillageMl>(translationDto);
            translation.VillageId = VillageId;
            translation.GpId = GpId;
            translation.BlockId = BlockId;
            await _unitOfWork.Repository<LocationVillageMl>().AddAsync(translation);
        }

        // Note: SaveChangesAsync is called in the main method
    }

    private async Task UpdateVillageTranslationsAsync(int VillageId, List<LocationVillageTranslationDto> translations)
    {
        // Delete existing translations
        var existingTranslations = await _unitOfWork.Repository<LocationVillageMl>()
            .GetAllByConditionAsync(t => t.VillageId == VillageId);

        if (existingTranslations.Any())
        {
            _unitOfWork.Repository<LocationVillageMl>().DeleteRange(existingTranslations);
        }

        // Add new translations
        foreach (var translationDto in translations)
        {
            var translation = _mapper.Map<LocationVillageMl>(translationDto);
            translation.VillageId = VillageId;
            await _unitOfWork.Repository<LocationVillageMl>().AddAsync(translation);
        }

        // Note: SaveChangesAsync is called in the main method
    }

    #endregion

    #region Location ML
    public async Task<ApiResponseDto<LocationStateMLDto>> CreateStateMLAsync(LocationStateMLDto createmlDto)
    {
        try
        {
            // 1?? Validate input
            if (createmlDto == null)
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("Create data cannot be null", 400);

            if (string.IsNullOrWhiteSpace(createmlDto.StateName))
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("State name is required", 400);

            // 2?? Check for existing state
            var existingState = await _unitOfWork.Repository<LocationStatesMl>()
                .GetByConditionAsync(s => s.StateId == createmlDto.StateId && s.LanguageCode == createmlDto.LanguageCode);

            if (existingState != null)
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("State code already exists", 409);

            // 3?? Map and insert the main state
            var newState = _mapper.Map<LocationStatesMl>(createmlDto);
            await _unitOfWork.Repository<LocationStatesMl>().AddAsync(newState);

            // ?? Save once here to get generated StateId
            await _unitOfWork.SaveChangesAsync();

            // 6?? Map and return result
            var resultDto = _mapper.Map<LocationStateMLDto>(newState);
            return ApiResponseDto<LocationStateMLDto>.SuccessResponse(resultDto, "State created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating state: {StateName}. Full exception: {Exception}", createmlDto?.StateName, ex.ToString());
            return ApiResponseDto<LocationStateMLDto>.ErrorResponse($"An error occurred while creating the state: {ex.Message}", 500);
        }
    }
    public async Task<ApiResponseDto<LocationStateMLDto>> UpdateStateMLAsync(int id, updateLocationStateMLDto updateDto)
    {
        try
        {
            // 1?? Validate input
            if (id <= 0)
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("Valid StateTranslationId is required", 400);

            if (updateDto == null)
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("Update data cannot be null", 400);

            if (string.IsNullOrWhiteSpace(updateDto.StateName))
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("State name is required", 400);

            // 2?? Fetch existing translation record by ID
            var existing = await _unitOfWork.Repository<LocationStatesMl>().GetByIdAsync(id);

            if (existing == null)
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("State translation not found", 404);

            // 3?? Update only the StateName
            existing.StateName = updateDto.StateName;

            // 4?? Save changes
            _unitOfWork.Repository<LocationStatesMl>().Update(existing);
            await _unitOfWork.SaveChangesAsync();

            // 5?? Map result
            var resultDto = _mapper.Map<LocationStateMLDto>(existing);
            return ApiResponseDto<LocationStateMLDto>.SuccessResponse(resultDto, "State translation updated successfully", 200);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating StateTranslationId {Id}", id);
            return ApiResponseDto<LocationStateMLDto>.ErrorResponse($"An error occurred while updating the state translation: {ex.Message}", 500);
        }
    }
    public async Task<ApiResponseDto<LocationStateMLDto>> deleteStateMLAsync(int id, deleteLocationStateMLDto updateDto)
    {
        try
        {
            // 1?? Validate input
            if (id <= 0)
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("Valid StateTranslationId is required", 400);

            if (updateDto == null)
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("Delete data cannot be null", 400);

            // 2?? Fetch existing translation record by ID
            var existing = await _unitOfWork.Repository<LocationStatesMl>().GetByIdAsync(id);

            if (existing == null)
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("State not found", 404);

            // 3?? Update only the State activation
            existing.IsActive = updateDto.IsActive;

            // 4?? Save changes
            _unitOfWork.Repository<LocationStatesMl>().Update(existing);
            await _unitOfWork.SaveChangesAsync();

            // 5?? Map result
            var resultDto = _mapper.Map<LocationStateMLDto>(existing);
            return ApiResponseDto<LocationStateMLDto>.SuccessResponse(resultDto, "State status has been updated successfully", 200);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating StateTranslationId {Id}", id);
            return ApiResponseDto<LocationStateMLDto>.ErrorResponse($"An error occurred while updating the status of state: {ex.Message}", 500);
        }
    }
    public async Task<ApiResponseDto<IEnumerable<LocationStateMLDto>>> GetAllStatesMLAsync()
    {
        try
        {
            var entities = await _unitOfWork.Repository<LocationStatesMl>().GetAllAsync();

            var result = entities.Select(e => new LocationStateMLDto
            {
                StateId = e.StateId,
                LanguageCode = e.LanguageCode,
                StateName = e.StateName
            });

            return ApiResponseDto<IEnumerable<LocationStateMLDto>>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving state ML data");
            return ApiResponseDto<IEnumerable<LocationStateMLDto>>.ErrorResponse("Failed to retrieve states");
        }
    }
    public async Task<ApiResponseDto<LocationStateMLDto>> GetStateMLByIdAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<LocationStatesMl>().GetByIdAsync(id);
            if (entity == null)
            {
                return ApiResponseDto<LocationStateMLDto>.ErrorResponse("State ML record not found", 404);
            }

            var dto = new LocationStateMLDto
            {
                StateId = entity.StateId,
                LanguageCode = entity.LanguageCode,
                StateName = entity.StateName
            };

            return ApiResponseDto<LocationStateMLDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving state ML by ID {Id}", id);
            return ApiResponseDto<LocationStateMLDto>.ErrorResponse("Internal server error");
        }
    }


    public async Task<ApiResponseDto<LocationDistrictMLDto>> CreateDistrictMLAsync(LocationDistrictMLDto createDto)
    {
        try
        {
            // Validate input
            if (createDto == null)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("Create data cannot be null", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.DistrictName))
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("District name is required", 400);
            }

            if (createDto.StateId <= 0)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("Valid State ID is required", 400);
            }

            // Check if state exists
            var state = await _unitOfWork.Repository<LocationState>()
                .GetByConditionAsync(s => s.StateId == createDto.StateId);

            if (state == null)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("State not found", 404);
            }

            // Check if district code already exists
            var existingDistrict = await _unitOfWork.Repository<LocationDistrictsMl>()
                .GetByConditionAsync(d => d.DistrictId == createDto.DistrictID && d.LanguageCode == createDto.LanguageCode);

            if (existingDistrict != null)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("District code already exists", 409);
            }

            // Map DTO to entity
            var newDistrict = _mapper.Map<LocationDistrictsMl>(createDto);

            // Add to repository
            await _unitOfWork.Repository<LocationDistrictsMl>().AddAsync(newDistrict);

            // Save all changes including translations
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationDistrictMLDto>(newDistrict);

            return ApiResponseDto<LocationDistrictMLDto>.SuccessResponse(resultDto, "District created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating district: {DistrictName}", createDto?.DistrictName);
            return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("An error occurred while creating the district", 500);
        }
    }
    public async Task<ApiResponseDto<LocationDistrictMLDto>> UpdateDistrictMLAsync(int id, updateLocationDistrictMLDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("Valid District ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingDistrict = await _unitOfWork.Repository<LocationDistrictsMl>()
                .GetByConditionAsync(d => d.DistrictTranslationId == id);

            if (existingDistrict == null)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("District not found", 404);
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.DistrictName))
            {
                existingDistrict.DistrictName = updateDto.DistrictName;
            }

            _unitOfWork.Repository<LocationDistrictsMl>().Update(existingDistrict);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationDistrictMLDto>(existingDistrict);

            return ApiResponseDto<LocationDistrictMLDto>.SuccessResponse(resultDto, "District updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating district with ID {DistrictId}", id);
            return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("An error occurred while updating the district", 500);
        }
    }
    public async Task<ApiResponseDto<LocationDistrictMLDto>> DeleteDistrictMLAsync(int id, deleteLocationDistrictMLDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("Valid District ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingDistrict = await _unitOfWork.Repository<LocationDistrictsMl>()
                .GetByConditionAsync(d => d.DistrictTranslationId == id);

            if (existingDistrict == null)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("District not found", 404);
            }

            // 3?? Update only the District activation
            existingDistrict.IsActive = updateDto.IsActive;

            _unitOfWork.Repository<LocationDistrictsMl>().Update(existingDistrict);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationDistrictMLDto>(existingDistrict);

            return ApiResponseDto<LocationDistrictMLDto>.SuccessResponse(resultDto, "District status has been updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating district with ID {DistrictId}", id);
            return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("An error occurred while updating the status of district", 500);
        }
    }
    public async Task<ApiResponseDto<IEnumerable<LocationDistrictMLDto>>> GetAllDistrictsMLAsync()
    {
        try
        {
            var entities = await _unitOfWork.Repository<LocationDistrictsMl>().GetAllAsync();

            var result = entities.Select(e => new LocationDistrictMLDto
            {
                DistrictID = Convert.ToInt32(e.DistrictId),
                LanguageCode = Convert.ToInt32(e.LanguageCode),
                DistrictName = e.DistrictName
            });

            return ApiResponseDto<IEnumerable<LocationDistrictMLDto>>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving district ML data");
            return ApiResponseDto<IEnumerable<LocationDistrictMLDto>>.ErrorResponse("Failed to retrieve districts");
        }
    }
    public async Task<ApiResponseDto<LocationDistrictMLDto>> GetDistrictMLByIdAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<LocationDistrictsMl>().GetByIdAsync(id);
            if (entity == null)
            {
                return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("District ML record not found", 404);
            }

            var dto = new LocationDistrictMLDto
            {
                DistrictID = Convert.ToInt32(entity.DistrictId),
                LanguageCode = Convert.ToInt32(entity.LanguageCode),
                DistrictName = entity.DistrictName
            };

            return ApiResponseDto<LocationDistrictMLDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving district ML by ID {Id}", id);
            return ApiResponseDto<LocationDistrictMLDto>.ErrorResponse("Internal server error");
        }
    }


    public async Task<ApiResponseDto<LocationBlockMLDto>> CreateBlockMLAsync(LocationBlockMLDto createDto)
    {
        try
        {
            // Validate input
            if (createDto == null)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Create data cannot be null", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.BlockName))
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Block name is required", 400);
            }

            if (createDto.DistrictId <= 0)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Valid District ID is required", 400);
            }

            // Check if district exists and get state ID
            var district = await _unitOfWork.Repository<LocationDistrictsMl>()
                .GetByConditionAsync(d => d.DistrictId == createDto.DistrictId);

            if (district == null)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("District not found", 404);
            }

            // Check if block code already exists
            var existingBlock = await _unitOfWork.Repository<LocationBlocksMl>()
                .GetByConditionAsync(b => b.BlockId == createDto.BlockId && b.LanguageCode == createDto.LanguageCode);

            if (existingBlock != null)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Block code already exists", 409);
            }

            // Map DTO to entity
            var newBlock = _mapper.Map<LocationBlocksMl>(createDto);

            // Add to repository
            await _unitOfWork.Repository<LocationBlocksMl>().AddAsync(newBlock);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationBlockMLDto>(newBlock);

            return ApiResponseDto<LocationBlockMLDto>.SuccessResponse(resultDto, "Block created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating block: {BlockName}", createDto?.BlockName);
            return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("An error occurred while creating the block", 500);
        }
    }
    public async Task<ApiResponseDto<LocationBlockMLDto>> UpdateBlockMLAsync(int id, updateLocationBlockMLDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Valid Block ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingBlock = await _unitOfWork.Repository<LocationBlocksMl>()
                .GetByConditionAsync(b => b.BlockTranslationId == id);

            if (existingBlock == null)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Block not found", 404);
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.BlockName))
            {
                existingBlock.BlockName = updateDto.BlockName;
            }

            _unitOfWork.Repository<LocationBlocksMl>().Update(existingBlock);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationBlockMLDto>(existingBlock);

            return ApiResponseDto<LocationBlockMLDto>.SuccessResponse(resultDto, "Block updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating block with ID {BlockId}", id);
            return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("An error occurred while updating the block", 500);
        }
    }
    public async Task<ApiResponseDto<LocationBlockMLDto>> DeleteBlockMLAsync(int id, deleteLocationBlockMLDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Valid Block ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingBlock = await _unitOfWork.Repository<LocationBlocksMl>()
                .GetByConditionAsync(b => b.BlockTranslationId == id);

            if (existingBlock == null)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Block not found", 404);
            }

            // 3?? Update only the Block activation
            existingBlock.IsActive = updateDto.IsActive;

            _unitOfWork.Repository<LocationBlocksMl>().Update(existingBlock);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationBlockMLDto>(existingBlock);

            return ApiResponseDto<LocationBlockMLDto>.SuccessResponse(resultDto, "Block status updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating block with ID {BlockId}", id);
            return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("An error occurred while updating the status of block", 500);
        }
    }
    public async Task<ApiResponseDto<IEnumerable<LocationBlockMLDto>>> GetAllBlocksMLAsync()
    {
        try
        {
            var entities = await _unitOfWork.Repository<LocationBlocksMl>().GetAllAsync();

            var result = entities.Select(e => new LocationBlockMLDto
            {
                BlockId = Convert.ToInt32(e.BlockId),
                LanguageCode = Convert.ToInt32(e.LanguageCode),
                BlockName = e.BlockName
            });

            return ApiResponseDto<IEnumerable<LocationBlockMLDto>>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving district ML data");
            return ApiResponseDto<IEnumerable<LocationBlockMLDto>>.ErrorResponse("Failed to retrieve blocks");
        }
    }
    public async Task<ApiResponseDto<LocationBlockMLDto>> GetBlockMLByIdAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<LocationBlocksMl>().GetByIdAsync(id);
            if (entity == null)
            {
                return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("State ML record not found", 404);
            }

            var dto = new LocationBlockMLDto
            {
                BlockId = Convert.ToInt32(entity.BlockId),
                LanguageCode = Convert.ToInt32(entity.LanguageCode),
                BlockName = entity.BlockName
            };

            return ApiResponseDto<LocationBlockMLDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving district ML by ID {Id}", id);
            return ApiResponseDto<LocationBlockMLDto>.ErrorResponse("Internal server error");
        }
    }

    public async Task<ApiResponseDto<LocationGpMLDto>> CreateGPMLAsync(LocationGpMLDto createDto)
    {
        try
        {
            // Validate input
            if (createDto == null)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("Create data cannot be null", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.GpName))
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("GP name is required", 400);
            }

            if (createDto.BlockID <= 0)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("Valid Block ID is required", 400);
            }

            // Check if block exists and get district/state IDs
            var block = await _unitOfWork.Repository<LocationBlock>()
                .GetByConditionAsync(b => b.BlockId == createDto.BlockID);

            if (block == null)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("Block not found", 404);
            }

            // Get district to get state ID
            var district = await _unitOfWork.Repository<LocationDistrict>()
                .GetByConditionAsync(d => d.DistrictId == block.DistrictId);

            if (district == null)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("District not found for this block", 404);
            }

            // Check if GP code already exists
            var existingGp = await _unitOfWork.Repository<LocationGpMl>()
                .GetByConditionAsync(g => g.GpId == createDto.GpID && g.LanguageCode == createDto.LanguageCode);

            if (existingGp != null)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("GP code already exists", 409);
            }

            // Map DTO to entity
            var newGp = _mapper.Map<LocationGpMl>(createDto);

            // Add to repository
            await _unitOfWork.Repository<LocationGpMl>().AddAsync(newGp);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationGpMLDto>(newGp);

            return ApiResponseDto<LocationGpMLDto>.SuccessResponse(resultDto, "GP created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating GP: {GpName}", createDto?.GpName);
            return ApiResponseDto<LocationGpMLDto>.ErrorResponse("An error occurred while creating the GP", 500);
        }
    }
    public async Task<ApiResponseDto<LocationGpMLDto>> UpdateGpMLAsync(int id, updateLocationGpMLDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("Valid GP ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingGp = await _unitOfWork.Repository<LocationGpMl>()
                .GetByConditionAsync(g => g.GpTranslationId == id);

            if (existingGp == null)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("GP not found", 404);
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.GpName))
            {
                existingGp.GpName = updateDto.GpName;
            }

            _unitOfWork.Repository<LocationGpMl>().Update(existingGp);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationGpMLDto>(existingGp);

            return ApiResponseDto<LocationGpMLDto>.SuccessResponse(resultDto, "GP updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating GP with ID {GpId}", id);
            return ApiResponseDto<LocationGpMLDto>.ErrorResponse("An error occurred while updating the GP", 500);
        }
    }
    public async Task<ApiResponseDto<LocationGpMLDto>> DeleteGpMLAsync(int id, deleteLocationGpMLDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("Valid GP ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingGp = await _unitOfWork.Repository<LocationGpMl>()
                .GetByConditionAsync(g => g.GpTranslationId == id);

            if (existingGp == null)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("GP not found", 404);
            }

            // 3?? Update only the Gp activation
            existingGp.IsActive = updateDto.IsActive;

            _unitOfWork.Repository<LocationGpMl>().Update(existingGp);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationGpMLDto>(existingGp);

            return ApiResponseDto<LocationGpMLDto>.SuccessResponse(resultDto, "GP status updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating GP with ID {GpId}", id);
            return ApiResponseDto<LocationGpMLDto>.ErrorResponse("An error occurred while updating the status of GP", 500);
        }
    }
    public async Task<ApiResponseDto<IEnumerable<LocationGpMLDto>>> GetAllGpMLAsync()
    {
        try
        {
            var entities = await _unitOfWork.Repository<LocationGpMl>().GetAllAsync();

            var result = entities.Select(e => new LocationGpMLDto
            {
                GpID = Convert.ToInt32(e.GpId),
                LanguageCode = Convert.ToInt32(e.LanguageCode),
                GpName = e.GpName
            });

            return ApiResponseDto<IEnumerable<LocationGpMLDto>>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving gp ML data");
            return ApiResponseDto<IEnumerable<LocationGpMLDto>>.ErrorResponse("Failed to retrieve gp");
        }
    }
    public async Task<ApiResponseDto<LocationGpMLDto>> GetGpMLByIdAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<LocationGpMl>().GetByIdAsync(id);
            if (entity == null)
            {
                return ApiResponseDto<LocationGpMLDto>.ErrorResponse("GP ML record not found", 404);
            }

            var dto = new LocationGpMLDto
            {
                GpID = Convert.ToInt32(entity.GpId),
                LanguageCode = Convert.ToInt32(entity.LanguageCode),
                GpName = entity.GpName
            };

            return ApiResponseDto<LocationGpMLDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving GP ML by ID {Id}", id);
            return ApiResponseDto<LocationGpMLDto>.ErrorResponse("Internal server error");
        }
    }

    public async Task<ApiResponseDto<LocationVillageMLDto>> CreateVillageMLAsync(LocationVillageMLDto createDto)
    {
        try
        {
            // Validate input
            if (createDto == null)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Create data cannot be null", 400);
            }

            if (string.IsNullOrWhiteSpace(createDto.VillageName))
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Village name is required", 400);
            }

            if (createDto.GpID <= 0)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Valid GP ID is required", 400);
            }

            // Check if GP exists and get block/district/state IDs
            var gp = await _unitOfWork.Repository<LocationGp>()
                .GetByConditionAsync(g => g.GpId == createDto.GpID, q => q.Include(g => g.Block)
                    .ThenInclude(b => b.District)
                    .ThenInclude(d => d.State));

            if (gp == null)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("GP not found", 404);
            }

            // Check if village code already exists
            var existingVillage = await _unitOfWork.Repository<LocationVillageMl>()
                .GetByConditionAsync(v => v.VillageId == createDto.VillageID && v.LanguageCode == createDto.LanguageCode);

            if (existingVillage != null)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Village code already exists", 409);
            }

            // Map DTO to entity
            var newVillage = _mapper.Map<LocationVillageMl>(createDto);

            // Add to repository
            await _unitOfWork.Repository<LocationVillageMl>().AddAsync(newVillage);
            await _unitOfWork.SaveChangesAsync();

            // Map back to DTO
            var resultDto = _mapper.Map<LocationVillageMLDto>(newVillage);

            return ApiResponseDto<LocationVillageMLDto>.SuccessResponse(resultDto, "Village created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating village: {VillageName}", createDto?.VillageName);
            return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("An error occurred while creating the village", 500);
        }
    }
    public async Task<ApiResponseDto<LocationVillageMLDto>> UpdateVillageMLAsync(int id, updateLocationVillageMLDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Valid Village ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingVillage = await _unitOfWork.Repository<LocationVillageMl>()
                .GetByConditionAsync(v => v.VillageTranslationId == id);

            if (existingVillage == null)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Village not found", 404);
            }

            // Update the main entity
            if (!string.IsNullOrWhiteSpace(updateDto.VillageName))
            {
                existingVillage.VillageName = updateDto.VillageName;
            }

            _unitOfWork.Repository<LocationVillageMl>().Update(existingVillage);
            await _unitOfWork.SaveChangesAsync();


            // Map back to DTO
            var resultDto = _mapper.Map<LocationVillageMLDto>(existingVillage);

            return ApiResponseDto<LocationVillageMLDto>.SuccessResponse(resultDto, "Village updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating village with ID {VillageId}", id);
            return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("An error occurred while updating the village", 500);
        }
    }
    public async Task<ApiResponseDto<LocationVillageMLDto>> DeleteVillageMLAsync(int id, deleteLocationVillageMLDto updateDto)
    {
        try
        {
            if (id <= 0)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Valid Village ID is required", 400);
            }

            if (updateDto == null)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Update data cannot be null", 400);
            }

            var existingVillage = await _unitOfWork.Repository<LocationVillageMl>()
                .GetByConditionAsync(v => v.VillageTranslationId == id);

            if (existingVillage == null)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Village not found", 404);
            }

            // 3?? Update only the Village activation
            existingVillage.IsActive = updateDto.IsActive;

            _unitOfWork.Repository<LocationVillageMl>().Update(existingVillage);
            await _unitOfWork.SaveChangesAsync();


            // Map back to DTO
            var resultDto = _mapper.Map<LocationVillageMLDto>(existingVillage);

            return ApiResponseDto<LocationVillageMLDto>.SuccessResponse(resultDto, "Village status updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating village with ID {VillageId}", id);
            return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("An error occurred while updating the status of village", 500);
        }
    }
    public async Task<ApiResponseDto<IEnumerable<LocationVillageMLDto>>> GetAllVillageMLAsync()
    {
        try
        {
            var entities = await _unitOfWork.Repository<LocationVillageMl>().GetAllAsync();

            var result = entities.Select(e => new LocationVillageMLDto
            {
                VillageID = Convert.ToInt32(e.VillageId),
                LanguageCode = Convert.ToInt32(e.LanguageCode),
                VillageName = e.VillageName
            });

            return ApiResponseDto<IEnumerable<LocationVillageMLDto>>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving village ML data");
            return ApiResponseDto<IEnumerable<LocationVillageMLDto>>.ErrorResponse("Failed to retrieve village");
        }
    }
    public async Task<ApiResponseDto<LocationVillageMLDto>> GetVillageMLByIdAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<LocationVillageMl>().GetByIdAsync(id);
            if (entity == null)
            {
                return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Village ML record not found", 404);
            }

            var dto = new LocationVillageMLDto
            {
                VillageID = Convert.ToInt32(entity.VillageId),
                LanguageCode = Convert.ToInt32(entity.LanguageCode),
                VillageName = entity.VillageName
            };

            return ApiResponseDto<LocationVillageMLDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving village ML by ID {Id}", id);
            return ApiResponseDto<LocationVillageMLDto>.ErrorResponse("Internal server error");
        }
    }

    #endregion

}
