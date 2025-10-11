using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

public class LabelMasterService : BaseService<TbllabelMaster, TbllabelMasterDto, CreateTbllabelMasterDto, UpdateTbllabelMasterDto>, ILabelMasterService
{
    private readonly IUnitOfWork _unitOfWork;

    public LabelMasterService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<LabelMasterService> logger) 
        : base(unitOfWork.Repository<TbllabelMaster>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<IEnumerable<TbllabelMasterDto>>> GetMastersAsync()
    {
        return await GetAllAsync(q => q.Include(m => m.Tbllabels));
    }

    public async Task<ApiResponseDto<TbllabelMasterDto>> GetMasterByIdAsync(int id)
    {
        return await GetByIdAsync(id, q => q.Include(m => m.Tbllabels));
    }

    public async Task<ApiResponseDto<TbllabelMasterDto>> CreateMasterAsync(CreateTbllabelMasterDto createDto)
    {
        try
        {
            var entity = _mapper.Map<TbllabelMaster>(createDto);
            entity.CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

            await _unitOfWork.Repository<TbllabelMaster>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var result = _mapper.Map<TbllabelMasterDto>(entity);
            return ApiResponseDto<TbllabelMasterDto>.SuccessResponse(result, "Label master created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating label master");
            return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Failed to create label master");
        }
    }

    public async Task<ApiResponseDto<TbllabelMasterDto>> UpdateMasterAsync(int id, UpdateTbllabelMasterDto updateDto)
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
            _logger.LogError(ex, "Error updating label master {Id}", id);
            return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Failed to update label master");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteMasterAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<TbllabelMaster>()
                .GetByConditionAsync(m => m.Id == id, q => q.Include(m => m.Tbllabels));
            
            if (entity == null)
                return ApiResponseDto<bool>.ErrorResponse("Label master not found", 404);

            // Delete associated labels first (cascade delete)
            if (entity.Tbllabels.Any())
            {
                _unitOfWork.Repository<Tbllabel>().DeleteRange(entity.Tbllabels);
            }
            
            _unitOfWork.Repository<TbllabelMaster>().Delete(entity);
            await _unitOfWork.SaveChangesAsync();
            
            return ApiResponseDto<bool>.SuccessResponse(true, "Label master deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting label master {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to delete label master");
        }
    }
}
