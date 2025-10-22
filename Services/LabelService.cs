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
            _logger.LogInformation("Starting label creation with data: {@CreateDto}", createDto);
            
            // Verify parent master exists
            var masterExists = await _unitOfWork.Repository<TbllabelMaster>()
                .ExistsAsync(m => m.LabelMasterId == createDto.LabelMasterId);

            if (!masterExists)
            {
                _logger.LogWarning("Parent label master {LabelMasterId} not found", createDto.LabelMasterId);
                return ApiResponseDto<TbllabelDto>.ErrorResponse("Parent label master not found", 404);
            }

            _logger.LogInformation("Parent label master exists, proceeding with creation");
            
            // Get the next Id (max + 1) for manual ID assignment
            var labels = await _unitOfWork.Repository<Tbllabel>().GetAllAsync();
            var maxId = labels.Any() ? labels.Max(l => l.Id) : 0;
            var nextId = maxId + 1;
            _logger.LogInformation("Next label Id will be: {NextId}", nextId);
            
            // Map the DTO to entity
            var label = _mapper.Map<Tbllabel>(createDto);
            label.Id = nextId; // Set the ID manually
            
            _logger.LogInformation("Adding label to repository");
            await _unitOfWork.Repository<Tbllabel>().AddAsync(label);
            
            _logger.LogInformation("Saving changes to database...");
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Changes saved successfully");
            
            var labelDto = _mapper.Map<TbllabelDto>(label);
            return ApiResponseDto<TbllabelDto>.SuccessResponse(labelDto, "Label created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating label: {Message}", ex.Message);
            _logger.LogError("Stack trace: {StackTrace}", ex.StackTrace);
            
            var innerEx = ex.InnerException;
            if (innerEx != null)
            {
                _logger.LogError("Inner exception: {InnerMessage}", innerEx.Message);
                _logger.LogError("Inner stack trace: {InnerStackTrace}", innerEx.StackTrace);
            }
            
            var detailedMessage = ex.InnerException?.Message ?? ex.Message;
            return ApiResponseDto<TbllabelDto>.ErrorResponse($"Failed to create label: {detailedMessage}");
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
