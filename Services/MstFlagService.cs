using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace ChildCreches.Services;

public class MstFlagService : BaseService<Mstflag, MstFlagDto, CreateMstFlagDto, UpdateMstFlagDto>, IMstFlagService
{
    private readonly IUnitOfWork _unitOfWork;

    public MstFlagService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MstFlagService> logger)
        : base(unitOfWork.Repository<Mstflag>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<MstFlagDto>> GetByIdAsync(int id)
    {
        return await base.GetByIdAsync(id);
    }

    public async Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetAllAsync()
    {
        return await base.GetAllAsync();
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<MstFlagDto>>> GetAllPaginatedAsync(PaginationDto pagination)
    {
        return await base.GetAllPaginatedAsync(pagination);
    }

    public override async Task<ApiResponseDto<MstFlagDto>> CreateAsync(CreateMstFlagDto createDto)
    {
        var result = await base.CreateAsync(createDto);
        if (result.Success)
        {
            await _unitOfWork.SaveChangesAsync();
        }
        return result;
    }

    public override async Task<ApiResponseDto<MstFlagDto>> UpdateAsync(int id, UpdateMstFlagDto updateDto)
    {
        var result = await base.UpdateAsync(id, updateDto);
        if (result.Success)
        {
            await _unitOfWork.SaveChangesAsync();
        }
        return result;
    }

    public override async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var flag = await _repository.GetByIdAsync(id);
            if (flag == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Flag not found", 404);
            }

            // Soft delete
            flag.IsActive = false;
            flag.UpdatedAt = DateTime.UtcNow;
            flag.UpdatedBy = "system";

            _repository.Update(flag);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Flag deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting flag with ID {FlagId}", id);
            return ApiResponseDto<bool>.ErrorResponse("Error deleting flag", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetActiveFlagsAsync()
    {
        return await base.FindAsync(f => f.IsActive);
    }

    public async Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetInactiveFlagsAsync()
    {
        return await base.FindAsync(f => !f.IsActive);
    }

    public async Task<ApiResponseDto<MstFlagWithValuesDto>> GetFlagWithValuesAsync(int flagId)
    {
        try
        {
            var flag = await _repository.GetByIdWithIncludeAsync(flagId, IncludeFlagValues);

            if (flag == null)
            {
                return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Flag not found", 404);
            }

            var flagWithValuesDto = _mapper.Map<MstFlagWithValuesDto>(flag);
            return ApiResponseDto<MstFlagWithValuesDto>.SuccessResponse(flagWithValuesDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag with values for ID {FlagId}", flagId);
            return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Error retrieving flag with values", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>> GetAllFlagsWithValuesAsync()
    {
        try
        {
            var flags = await _repository.FindWithIncludeAsync(f => f.IsActive, IncludeFlagValues);
            var flagWithValuesDtos = _mapper.Map<IEnumerable<MstFlagWithValuesDto>>(flags);
            return ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>.SuccessResponse(flagWithValuesDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all flags with values");
            return ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>.ErrorResponse("Error retrieving flags with values", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>> GetAllFlagsWithValuesPaginatedAsync(PaginationDto pagination)
    {
        try
        {
            var totalRecords = await _repository.CountAsync(f => f.IsActive);
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var flags = await _repository.GetPagedAsync(
                pagination.PageNumber,
                pagination.PageSize,
                f => f.IsActive,
                IncludeFlagValues
            );

            var flagWithValuesDtos = _mapper.Map<IEnumerable<MstFlagWithValuesDto>>(flags);

            var paginatedResponse = new PaginatedResponseDto<MstFlagWithValuesDto>
            {
                Data = flagWithValuesDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>.SuccessResponse(paginatedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated flags with values");
            return ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>.ErrorResponse("Error retrieving flags with values", 500);
        }
    }

    public async Task<ApiResponseDto<MstFlagWithValuesDto>> CreateFlagWithValuesAsync(CreateMstFlagWithValuesDto createDto)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            // Create the flag
            var flag = new Mstflag
            {
                FlagName = createDto.FlagName,
                Description = createDto.Description,
                IsActive = createDto.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "system" // TODO: Get from current user context
            };

            await _repository.AddAsync(flag);
            await _unitOfWork.SaveChangesAsync();

            // Create the flag values
            if (createDto.FlagValues != null && createDto.FlagValues.Any())
            {
                var flagValues = new List<FlagValue>();
                foreach (var valueDto in createDto.FlagValues)
                {
                    var flagValue = new FlagValue
                    {
                        ValueId = valueDto.ValueId,
                        Value = valueDto.Value,
                        FlagId = flag.Id,
                        Sequence = valueDto.Sequence,
                        Icon = valueDto.Icon,
                        Languageid = valueDto.Languageid,
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "system"
                    };
                    flagValues.Add(flagValue);
                }

                await _unitOfWork.Repository<FlagValue>().AddRangeAsync(flagValues);
                await _unitOfWork.SaveChangesAsync();
            }

            await _unitOfWork.CommitTransactionAsync();

            // Return the created flag with values
            var result = await GetFlagWithValuesAsync(flag.Id);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating flag with values");
            return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Error creating flag with values", 500);
        }
    }

    public async Task<ApiResponseDto<MstFlagWithValuesDto>> UpdateFlagWithValuesAsync(int flagId, UpdateMstFlagWithValuesDto updateDto)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var flag = await _repository
                .GetByIdWithIncludeAsync(flagId, IncludeFlagValues);

            if (flag == null)
            {
                return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Flag not found", 404);
            }

            // Update flag properties
            if (!string.IsNullOrEmpty(updateDto.FlagName))
                flag.FlagName = updateDto.FlagName;
            if (!string.IsNullOrEmpty(updateDto.Description))
                flag.Description = updateDto.Description;
            if (updateDto.IsActive.HasValue)
                flag.IsActive = updateDto.IsActive.Value;
            flag.UpdatedAt = DateTime.UtcNow;
            flag.UpdatedBy = "system";

            // Update flag values if provided
            if (updateDto.FlagValues != null && updateDto.FlagValues.Any())
            {
                // Soft delete existing values
                foreach (var existingValue in flag.FlagValues)
                {
                    existingValue.IsDeleted = true;
                    existingValue.UpdatedAt = DateTime.UtcNow;
                    existingValue.UpdatedBy = "system";
                }

                // Add new values
                var newFlagValues = new List<FlagValue>();
                foreach (var valueDto in updateDto.FlagValues)
                {
                    var flagValue = new FlagValue
                    {
                        ValueId = flag.FlagValues.Count + newFlagValues.Count + 1,
                        Value = valueDto.Value,
                        FlagId = flag.Id,
                        Sequence = valueDto.Sequence,
                        Icon = valueDto.Icon,
                        Languageid = valueDto.Languageid,
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "system"
                    };
                    newFlagValues.Add(flagValue);
                }

                await _unitOfWork.Repository<FlagValue>().AddRangeAsync(newFlagValues);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            // Return updated flag with values
            var result = await GetFlagWithValuesAsync(flagId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating flag with values for ID {FlagId}", flagId);
            return ApiResponseDto<MstFlagWithValuesDto>.ErrorResponse("Error updating flag with values", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteFlagWithValuesAsync(int flagId)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var flag = await _repository
                .GetByIdWithIncludeAsync(flagId, IncludeFlagValues);

            if (flag == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Flag not found", 404);
            }

            // Soft delete all flag values
            foreach (var flagValue in flag.FlagValues)
            {
                flagValue.IsDeleted = true;
                flagValue.UpdatedAt = DateTime.UtcNow;
                flagValue.UpdatedBy = "system";
            }

            // Soft delete the flag
            flag.IsActive = false;
            flag.UpdatedAt = DateTime.UtcNow;
            flag.UpdatedBy = "system";

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Flag and all values deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting flag with values for ID {FlagId}", flagId);
            return ApiResponseDto<bool>.ErrorResponse("Error deleting flag with values", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<MstFlagDto>>> SearchFlagsAsync(string searchTerm)
    {
        return await base.FindAsync(f => f.FlagName.Contains(searchTerm) || (f.Description != null && f.Description.Contains(searchTerm)));
    }

    public async Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetFlagsByStatusAsync(bool isActive)
    {
        return await base.FindAsync(f => f.IsActive == isActive);
    }

    /// <summary>
    /// Helper method to include flag values
    /// </summary>
    private static Func<IQueryable<Mstflag>, IIncludableQueryable<Mstflag, object?>> IncludeFlagValues => query => query
        .Include(f => f.FlagValues.Where(fv => !fv.IsDeleted));
}
