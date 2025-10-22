using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

public class MstFlagService : BaseService<Mstflag, MstFlagDto, CreateMstFlagDto, UpdateMstFlagDto>, IMstFlagService
{
    private readonly IUnitOfWork _unitOfWork;

    public MstFlagService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MstFlagService> logger)
        : base(unitOfWork.Repository<Mstflag>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetFlagsAsync()
    {
        return await GetAllAsync(q => q.Include(f => f.FlagValues));
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<MstFlagDto>>> GetFlagsPaginatedAsync(PaginationDto pagination)
    {
        return await GetAllPaginatedAsync(pagination, null, q => q.Include(f => f.FlagValues));
    }

    public async Task<ApiResponseDto<MstFlagDto>> GetFlagByIdAsync(int id)
    {
        return await GetByIdAsync(id, q => q.Include(f => f.FlagValues));
    }

    public async Task<ApiResponseDto<MstFlagDto>> CreateFlagAsync(CreateMstFlagDto createDto)
    {
        try
        {
            _logger.LogInformation("Starting flag creation with data: {@CreateDto}", createDto);

            // Get the next Id (max + 1) for manual ID assignment
            var flags = await _unitOfWork.Repository<Mstflag>().GetAllAsync();
            var maxId = flags.Any() ? flags.Max(f => f.Id) : 0;
            var nextId = maxId + 1;
            _logger.LogInformation("Next flag Id will be: {NextId}", nextId);

            // Map the DTO to entity
            var flag = _mapper.Map<Mstflag>(createDto);
            flag.Id = nextId; // Set the ID manually
            flag.CreatedAt = DateTime.UtcNow;
            flag.CreatedBy = null; // Set to null to avoid constraint issues

            _logger.LogInformation("Adding flag to repository");
            await _unitOfWork.Repository<Mstflag>().AddAsync(flag);

            _logger.LogInformation("Saving changes to database...");
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Changes saved successfully");

            var flagDto = _mapper.Map<MstFlagDto>(flag);
            return ApiResponseDto<MstFlagDto>.SuccessResponse(flagDto, "Flag created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating flag: {Message}", ex.Message);
            _logger.LogError("Stack trace: {StackTrace}", ex.StackTrace);

            var innerEx = ex.InnerException;
            if (innerEx != null)
            {
                _logger.LogError("Inner exception: {InnerMessage}", innerEx.Message);
                _logger.LogError("Inner stack trace: {InnerStackTrace}", innerEx.StackTrace);
            }

            var detailedMessage = ex.InnerException?.Message ?? ex.Message;
            return ApiResponseDto<MstFlagDto>.ErrorResponse($"An error occurred while creating the flag: {detailedMessage}");
        }
    }

    public async Task<ApiResponseDto<MstFlagDto>> UpdateFlagAsync(int id, UpdateMstFlagDto updateDto)
    {
        try
        {
            _logger.LogInformation("Starting flag update for ID {Id} with data: {@UpdateDto}", id, updateDto);

            // Get the existing flag
            var existingFlag = await _unitOfWork.Repository<Mstflag>().GetByConditionAsync(f => f.Id == id);
            if (existingFlag == null)
            {
                _logger.LogWarning("Flag with ID {Id} not found", id);
                return ApiResponseDto<MstFlagDto>.ErrorResponse("Flag not found", 404);
            }

            // Map the DTO to entity, preserving the ID and timestamps
            var flag = _mapper.Map<Mstflag>(updateDto);
            flag.Id = id; // Preserve the original ID
            flag.CreatedAt = existingFlag.CreatedAt; // Preserve original creation timestamp
            flag.CreatedBy = existingFlag.CreatedBy; // Preserve original creator
            flag.UpdatedAt = DateTime.UtcNow; // Set update timestamp
            flag.UpdatedBy = null; // Set to null to avoid constraint issues

            _logger.LogInformation("Updating flag in repository");
            _unitOfWork.Repository<Mstflag>().Update(flag);

            _logger.LogInformation("Saving changes to database...");
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Changes saved successfully");

            var flagDto = _mapper.Map<MstFlagDto>(flag);
            return ApiResponseDto<MstFlagDto>.SuccessResponse(flagDto, "Flag updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating flag {Id}: {Message}", id, ex.Message);
            _logger.LogError("Stack trace: {StackTrace}", ex.StackTrace);

            var innerEx = ex.InnerException;
            if (innerEx != null)
            {
                _logger.LogError("Inner exception: {InnerMessage}", innerEx.Message);
                _logger.LogError("Inner stack trace: {InnerStackTrace}", innerEx.StackTrace);
            }

            var detailedMessage = ex.InnerException?.Message ?? ex.Message;
            return ApiResponseDto<MstFlagDto>.ErrorResponse($"An error occurred while updating the flag: {detailedMessage}");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteFlagAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<Mstflag>()
                .GetByConditionAsync(f => f.Id == id, q => q.Include(f => f.FlagValues));

            if (entity == null)
                return ApiResponseDto<bool>.ErrorResponse("Flag not found", 404);

            // Delete associated flag values first (cascade delete)
            if (entity.FlagValues.Any())
            {
                _unitOfWork.Repository<FlagValue>().DeleteRange(entity.FlagValues);
            }

            _unitOfWork.Repository<Mstflag>().Delete(entity);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Flag deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting flag {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to delete flag");
        }
    }

    // New methods for nested JSON structure
    public async Task<ApiResponseDto<MstFlagWithValuesDto>> GetFlagWithValuesByIdAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<Mstflag>()
                .GetByConditionAsync(f => f.Id == id, q => q.Include(f => f.FlagValues.Where(fv => !fv.IsDeleted)));

            if (entity == null)
                return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Flag not found", 404);

            var dto = _mapper.Map<MstFlagWithValuesDto>(entity);
            return ApiResponseDto<MstFlagWithValuesDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag with values for ID {Id}", id);
            return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Failed to retrieve flag with values");
        }
    }

    public async Task<ApiResponseDto<MstFlagWithValuesDto>> GetFlagWithValuesByNameAsync(string flagName)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(flagName))
                return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Flag name is required", 400);

            var entity = await _unitOfWork.Repository<Mstflag>()
                .GetByConditionAsync(f => f.FlagName.ToLower() == flagName.ToLower(), 
                    q => q.Include(f => f.FlagValues.Where(fv => !fv.IsDeleted)));

            if (entity == null)
                return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Flag not found", 404);

            var dto = _mapper.Map<MstFlagWithValuesDto>(entity);
            return ApiResponseDto<MstFlagWithValuesDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag with values for name {FlagName}", flagName);
            return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Failed to retrieve flag with values");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>> GetAllFlagsWithValuesAsync()
    {
        try
        {
            var entities = await _unitOfWork.Repository<Mstflag>()
                .GetAllWithIncludeAsync(q => q.Include(f => f.FlagValues.Where(fv => !fv.IsDeleted)));

            var activeEntities = entities.Where(f => f.IsActive);
            var dtos = _mapper.Map<IEnumerable<MstFlagWithValuesDto>>(activeEntities);
            return ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>.SuccessResponse(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all flags with values");
            return ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>.ErrorResponse("Failed to retrieve flags with values");
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>> GetAllFlagsWithValuesPaginatedAsync(PaginationDto pagination)
    {
        try
        {
            var totalRecords = await _unitOfWork.Repository<Mstflag>().GetTotalCountAsync(f => f.IsActive);
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var entities = await _unitOfWork.Repository<Mstflag>().GetPagedAsync(
                pagination.PageNumber,
                pagination.PageSize,
                f => f.IsActive,
                q => q.Include(f => f.FlagValues.Where(fv => !fv.IsDeleted))
            );

            var mappedData = _mapper.Map<IEnumerable<MstFlagWithValuesDto>>(entities);
            var paginatedResponse = new PaginatedResponseDto<MstFlagWithValuesDto>
            {
                Data = mappedData,
                TotalRecords = totalRecords,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalPages = totalPages,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>.SuccessResponse(paginatedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated flags with values");
            return ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>.ErrorResponse("Failed to retrieve paginated flags with values");
        }
    }
}