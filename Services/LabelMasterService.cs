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
            var masters = await _unitOfWork.Repository<TbllabelMaster>().GetAllAsync();
            var result = new List<TbllabelMasterDto>();

            foreach (var m in masters)
            {
                var labels = await _unitOfWork.Repository<Tbllabel>()
                    .FindAsync(l => l.Labelmasterid == m.LabelMasterId);
                var labelDtos = _mapper.Map<IEnumerable<TbllabelDto>>(labels);

                result.Add(new TbllabelMasterDto(
                    m.LabelMasterId,
                    m.LblKey,
                    m.LblText,
                    m.Icon,
                    m.ScreenId,
                    m.IsActive,
                    labelDtos
                ));
            }

            return ApiResponseDto<IEnumerable<TbllabelMasterDto>>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving label masters: {Message}", ex.Message);
            return ApiResponseDto<IEnumerable<TbllabelMasterDto>>.ErrorResponse(
                $"Error retrieving label masters: {ex.InnerException?.Message ?? ex.Message}", 500);
        }
    }

    public async Task<ApiResponseDto<TbllabelMasterDto>> GetMasterByIdAsync(int id)
    {
        try
        {
            var master = await _unitOfWork.Repository<TbllabelMaster>().GetByIdAsync(id);
            if (master == null) return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Label master not found", 404);

            var labels = await _unitOfWork.Repository<Tbllabel>()
                .FindAsync(l => l.Labelmasterid == master.LabelMasterId);
            var labelDtos = _mapper.Map<IEnumerable<TbllabelDto>>(labels);

            var dto = new TbllabelMasterDto(
                master.LabelMasterId,
                master.LblKey,
                master.LblText,
                master.Icon,
                master.ScreenId,
                master.IsActive,
                labelDtos
            );
            return ApiResponseDto<TbllabelMasterDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving label master {Id}", id);
            return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Error retrieving label master", 500);
        }
    }

    public async Task<ApiResponseDto<TbllabelMasterDto>> CreateMasterAsync(CreateTbllabelMasterDto createDto)
    {
        try
        {
            var entity = _mapper.Map<TbllabelMaster>(createDto);

            await _unitOfWork.Repository<TbllabelMaster>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            // Reload with navigation properties
            var created = await _unitOfWork.Repository<TbllabelMaster>().GetByIdAsync(entity.LabelMasterId);
            if (created == null)
            {
                return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Failed to retrieve created label master", 500);
            }

            var labels = await _unitOfWork.Repository<Tbllabel>().FindAsync(l => l.Labelmasterid == created.LabelMasterId);
            var labelDtos = _mapper.Map<IEnumerable<TbllabelDto>>(labels);
            var result = new TbllabelMasterDto(created.LabelMasterId, created.LblKey, created.LblText, created.Icon, created.ScreenId, created.IsActive, labelDtos);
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
            var updatedEntity = await _unitOfWork.Repository<TbllabelMaster>().GetByIdAsync(id);
            if (updatedEntity == null)
            {
                return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Failed to retrieve updated label master", 500);
            }
            var labels = await _unitOfWork.Repository<Tbllabel>().FindAsync(l => l.Labelmasterid == updatedEntity.LabelMasterId);
            var labelDtos = _mapper.Map<IEnumerable<TbllabelDto>>(labels);
            var result = new TbllabelMasterDto(updatedEntity.LabelMasterId, updatedEntity.LblKey, updatedEntity.LblText, updatedEntity.Icon, updatedEntity.ScreenId, updatedEntity.IsActive, labelDtos);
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
                .GetByConditionAsync(m => m.LabelMasterId == id);

            if (entity == null)
                return ApiResponseDto<bool>.ErrorResponse("Label master not found", 404);

            // Delete associated labels first (manual cascade)
            var labels = await _unitOfWork.Repository<Tbllabel>().FindAsync(l => l.Labelmasterid == entity.LabelMasterId);
            if (labels.Any()) _unitOfWork.Repository<Tbllabel>().DeleteRange(labels);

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
