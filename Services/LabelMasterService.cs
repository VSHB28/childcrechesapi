using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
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
        try
        {
            var entities = await _unitOfWork.Repository<TbllabelMaster>()
                .GetAllWithIncludeAsync(q => q.Include(m => m.Tbllabels));
            
            var dtos = _mapper.Map<IEnumerable<TbllabelMasterDto>>(entities);
            return ApiResponseDto<IEnumerable<TbllabelMasterDto>>.SuccessResponse(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving label masters: {Message}", ex.Message);
            _logger.LogError("Stack trace: {StackTrace}", ex.StackTrace);
            
            var innerEx = ex.InnerException;
            if (innerEx != null)
            {
                _logger.LogError("Inner exception: {InnerMessage}", innerEx.Message);
                _logger.LogError("Inner stack trace: {InnerStackTrace}", innerEx.StackTrace);
            }
            
            return ApiResponseDto<IEnumerable<TbllabelMasterDto>>.ErrorResponse(
                $"Error retrieving label masters: {ex.InnerException?.Message ?? ex.Message}", 500);
        }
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

            await _unitOfWork.Repository<TbllabelMaster>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            // Reload with navigation properties
            var createdEntity = await _unitOfWork.Repository<TbllabelMaster>()
                .GetByIdWithIncludeAsync(entity.LabelMasterId, q => q.Include(m => m.Tbllabels));

            if (createdEntity == null)
            {
                return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Failed to retrieve created label master", 500);
            }

            var result = _mapper.Map<TbllabelMasterDto>(createdEntity);
            return ApiResponseDto<TbllabelMasterDto>.SuccessResponse(result, "Label master created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating label master");
            return ApiResponseDto<TbllabelMasterDto>.ErrorResponse($"Failed to create label master: {ex.Message}", 500);
        }
    }

    public async Task<ApiResponseDto<TbllabelMasterDto>> UpdateMasterAsync(int id, UpdateTbllabelMasterDto updateDto)
    {
        try
        {
            var entity = await _unitOfWork.Repository<TbllabelMaster>().GetByIdAsync(id);
            if (entity == null)
            {
                return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Label master not found", 404);
            }

            _mapper.Map(updateDto, entity);
            _unitOfWork.Repository<TbllabelMaster>().Update(entity);
            await _unitOfWork.SaveChangesAsync();

            // Reload with navigation properties
            var updatedEntity = await _unitOfWork.Repository<TbllabelMaster>()
                .GetByIdWithIncludeAsync(id, q => q.Include(m => m.Tbllabels));

            if (updatedEntity == null)
            {
                return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Failed to retrieve updated label master", 500);
            }

            var result = _mapper.Map<TbllabelMasterDto>(updatedEntity);
            return ApiResponseDto<TbllabelMasterDto>.SuccessResponse(result, "Label master updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating label master {Id}", id);
            return ApiResponseDto<TbllabelMasterDto>.ErrorResponse($"Failed to update label master: {ex.Message}", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteMasterAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<TbllabelMaster>()
                .GetByConditionAsync(m => m.LabelMasterId == id, q => q.Include(m => m.Tbllabels));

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
