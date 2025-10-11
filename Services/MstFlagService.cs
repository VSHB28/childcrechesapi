using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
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
            var result = await CreateAsync(createDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating flag");
            return ApiResponseDto<MstFlagDto>.ErrorResponse("Failed to create flag");
        }
    }

    public async Task<ApiResponseDto<MstFlagDto>> UpdateFlagAsync(int id, UpdateMstFlagDto updateDto)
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
            _logger.LogError(ex, "Error updating flag {Id}", id);
            return ApiResponseDto<MstFlagDto>.ErrorResponse("Failed to update flag");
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
}