using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

public class LabelService : BaseService<Tbllabel, TbllabelDto, CreateTbllabelDto, UpdateTbllabelDto>, ILabelService
{
    private readonly IUnitOfWork _unitOfWork;

    public LabelService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<LabelService> logger)
        : base(unitOfWork.Repository<Tbllabel>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<IEnumerable<TbllabelDto>>> GetAllAsync()
    {
        return await base.GetAllAsync(q => q.Include(l => l.LabelMaster));
    }

    public async Task<ApiResponseDto<IEnumerable<TbllabelDto>>> GetLabelsByMasterAsync(int masterId)
    {
        try
        {
            // Verify master exists
            var masterExists = await _unitOfWork.Repository<TbllabelMaster>()
                .ExistsAsync(m => m.LabelMasterId == masterId);

            if (!masterExists)
                return ApiResponseDto<IEnumerable<TbllabelDto>>.ErrorResponse("Label master not found", 404);

            return await FindAsync(l => l.LabelMasterId == masterId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting labels by master {MasterId}", masterId);
            return ApiResponseDto<IEnumerable<TbllabelDto>>.ErrorResponse("Failed to retrieve labels");
        }
    }

    public async Task<ApiResponseDto<TbllabelDto>> GetLabelByIdAsync(int id)
    {
        return await GetByIdAsync(id, q => q.Include(l => l.LabelMaster));
    }

    public async Task<ApiResponseDto<TbllabelDto>> CreateLabelAsync(CreateTbllabelDto createDto)
    {
        try
        {
            // Verify parent master exists
            var masterExists = await _unitOfWork.Repository<TbllabelMaster>()
                .ExistsAsync(m => m.LabelMasterId == createDto.LabelMasterId);

            if (!masterExists)
                return ApiResponseDto<TbllabelDto>.ErrorResponse("Parent label master not found", 404);

            var result = await CreateAsync(createDto);
            if (result.Success)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating label");
            return ApiResponseDto<TbllabelDto>.ErrorResponse("Failed to create label");
        }
    }

    public async Task<ApiResponseDto<TbllabelDto>> UpdateLabelAsync(int id, UpdateTbllabelDto updateDto)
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
            _logger.LogError(ex, "Error updating label {Id}", id);
            return ApiResponseDto<TbllabelDto>.ErrorResponse("Failed to update label");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteLabelAsync(int id)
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
            _logger.LogError(ex, "Error deleting label {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to delete label");
        }
    }
}
