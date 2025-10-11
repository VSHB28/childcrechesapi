using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

public class FlagValueService : BaseService<FlagValue, FlagValueDto, CreateFlagValueDto, UpdateFlagValueDto>, IFlagValueService
{
    private readonly IUnitOfWork _unitOfWork;

    public FlagValueService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<FlagValueService> logger) 
        : base(unitOfWork.Repository<FlagValue>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetAllFlagValuesAsync()
    {
        return await FindAsync(fv => !fv.IsDeleted, q => q.Include(fv => fv.Flag));
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetAllFlagValuesPaginatedAsync(PaginationDto pagination)
    {
        return await GetAllPaginatedAsync(pagination, fv => !fv.IsDeleted, q => q.Include(fv => fv.Flag));
    }

    public async Task<ApiResponseDto<FlagValueDto>> GetFlagValueByIdAsync(int id)
    {
        return await GetByIdAsync(id, q => q.Include(fv => fv.Flag));
    }

    public async Task<ApiResponseDto<FlagValueDto>> CreateFlagValueAsync(CreateFlagValueDto createDto)
    {
        try
        {
            // Verify parent flag exists
            var flagExists = await _unitOfWork.Repository<Mstflag>()
                .ExistsAsync(f => f.Id == createDto.FlagId);
            
            if (!flagExists)
                return ApiResponseDto<FlagValueDto>.ErrorResponse("Parent flag not found", 404);

            var result = await CreateAsync(createDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating flag value");
            return ApiResponseDto<FlagValueDto>.ErrorResponse("Failed to create flag value");
        }
    }

    public async Task<ApiResponseDto<FlagValueDto>> UpdateFlagValueAsync(int id, UpdateFlagValueDto updateDto)
    {
        try
        {
            var result = await UpdateAsync(id, updateDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating flag value {Id}", id);
            return ApiResponseDto<FlagValueDto>.ErrorResponse("Failed to update flag value");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteFlagValueAsync(int id)
    {
        try
        {
            var result = await DeleteAsync(id);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting flag value {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to delete flag value");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetFlagValuesByFlagIdAsync(int flagId)
    {
        try
        {
            // Verify flag exists
            var flagExists = await _unitOfWork.Repository<Mstflag>()
                .ExistsAsync(f => f.Id == flagId);
            
            if (!flagExists)
                return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("Flag not found", 404);

            return await FindAsync(fv => fv.FlagId == flagId && !fv.IsDeleted, q => q.Include(fv => fv.Flag));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting flag values by flag {FlagId}", flagId);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("Failed to retrieve flag values");
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetFlagValuesByFlagIdPaginatedAsync(int flagId, PaginationDto pagination)
    {
        try
        {
            // Verify flag exists
            var flagExists = await _unitOfWork.Repository<Mstflag>()
                .ExistsAsync(f => f.Id == flagId);
            
            if (!flagExists)
                return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.ErrorResponse("Flag not found", 404);

            return await GetAllPaginatedAsync(pagination, fv => fv.FlagId == flagId && !fv.IsDeleted, q => q.Include(fv => fv.Flag));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paginated flag values by flag {FlagId}", flagId);
            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.ErrorResponse("Failed to retrieve paginated flag values");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveFlagValuesAsync()
    {
        return await FindAsync(fv => !fv.IsDeleted, q => q.Include(fv => fv.Flag));
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveFlagValuesByFlagIdAsync(int flagId)
    {
        try
        {
            // Verify flag exists
            var flagExists = await _unitOfWork.Repository<Mstflag>()
                .ExistsAsync(f => f.Id == flagId);
            
            if (!flagExists)
                return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("Flag not found", 404);

            return await FindAsync(fv => fv.FlagId == flagId && !fv.IsDeleted, q => q.Include(fv => fv.Flag));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active flag values by flag {FlagId}", flagId);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("Failed to retrieve active flag values");
        }
    }

    public async Task<ApiResponseDto<bool>> UpdateSequenceAsync(int id, int sequence)
    {
        try
        {
            var entity = await _unitOfWork.Repository<FlagValue>().GetByIdAsync(id);
            if (entity == null)
                return ApiResponseDto<bool>.ErrorResponse("Flag value not found", 404);

            entity.Sequence = sequence;
            entity.UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            
            _unitOfWork.Repository<FlagValue>().Update(entity);
            await _unitOfWork.SaveChangesAsync();
            
            return ApiResponseDto<bool>.SuccessResponse(true, "Sequence updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating sequence for flag value {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to update sequence");
        }
    }

    public async Task<ApiResponseDto<bool>> ReorderValuesAsync(int flagId, List<int> orderedIds)
    {
        try
        {
            // Verify flag exists
            var flagExists = await _unitOfWork.Repository<Mstflag>()
                .ExistsAsync(f => f.Id == flagId);
            
            if (!flagExists)
                return ApiResponseDto<bool>.ErrorResponse("Flag not found", 404);

            var flagValues = await _unitOfWork.Repository<FlagValue>()
                .GetAllByConditionAsync(fv => fv.FlagId == flagId && !fv.IsDeleted);

            foreach (var flagValue in flagValues)
            {
                var newSequence = orderedIds.IndexOf(flagValue.Id) + 1;
                if (newSequence > 0)
                {
                    flagValue.Sequence = newSequence;
                    flagValue.UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
                    _unitOfWork.Repository<FlagValue>().Update(flagValue);
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return ApiResponseDto<bool>.SuccessResponse(true, "Values reordered successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reordering values for flag {FlagId}", flagId);
            return ApiResponseDto<bool>.ErrorResponse("Failed to reorder values");
        }
    }
}
