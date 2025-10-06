using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

public class TbllabelService : ITbllabelService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<TbllabelService> _logger;

    public TbllabelService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<TbllabelService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<IEnumerable<TbllabelMasterDto>>> GetMastersAsync()
    {
        try
        {
            var masters = await _unitOfWork.Repository<TbllabelMaster>().GetAllAsync();
            var result = _mapper.Map<IEnumerable<TbllabelMasterDto>>(masters);
            return ApiResponseDto<IEnumerable<TbllabelMasterDto>>.SuccessResponse(result, "Masters retrieved");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting label masters");
            return ApiResponseDto<IEnumerable<TbllabelMasterDto>>.ErrorResponse("Failed to get masters");
        }
    }

    public async Task<ApiResponseDto<TbllabelMasterDto>> GetMasterByIdAsync(int id)
    {
        try
        {
            var master = await _unitOfWork.Repository<TbllabelMaster>()
                .GetByConditionAsync(m => m.Id == id, q => q.Include(m => m.Tbllabels));
            if (master == null)
                return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Master not found", 404);

            var dto = _mapper.Map<TbllabelMasterDto>(master);
            return ApiResponseDto<TbllabelMasterDto>.SuccessResponse(dto, "Master retrieved");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting label master {Id}", id);
            return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Failed to get master");
        }
    }

    public async Task<ApiResponseDto<TbllabelMasterDto>> CreateMasterAsync(CreateTbllabelMasterDto createDto)
    {
        try
        {
            var entity = _mapper.Map<TbllabelMaster>(createDto);
            if (createDto.Labels != null)
            {
                foreach (var l in createDto.Labels)
                {
                    entity.Tbllabels.Add(new Tbllabel
                    {
                        LabelMasterId = entity.Id, // will be set after save
                        LblKey = l.LblKey,
                        LabelValue = l.LabelValue,
                        IsActive = l.IsActive,
                        CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified),
                        CreatedBy = l.CreatedBy
                    });
                }
            }

            entity.CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            await _unitOfWork.Repository<TbllabelMaster>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            // ensure children have foreign key
            foreach (var c in entity.Tbllabels)
            {
                c.LabelMasterId = entity.Id;
            }
            await _unitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<TbllabelMasterDto>(entity);
            return ApiResponseDto<TbllabelMasterDto>.SuccessResponse(dto, "Master created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating label master");
            return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Failed to create master");
        }
    }

    public async Task<ApiResponseDto<TbllabelMasterDto>> UpdateMasterAsync(int id, UpdateTbllabelMasterDto updateDto)
    {
        try
        {
            var entity = await _unitOfWork.Repository<TbllabelMaster>().GetByIdAsync(id);
            if (entity == null)
                return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Master not found", 404);

            _mapper.Map(updateDto, entity);
            entity.UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            _unitOfWork.Repository<TbllabelMaster>().Update(entity);
            await _unitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<TbllabelMasterDto>(entity);
            return ApiResponseDto<TbllabelMasterDto>.SuccessResponse(dto, "Master updated");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating label master {Id}", id);
            return ApiResponseDto<TbllabelMasterDto>.ErrorResponse("Failed to update master");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteMasterAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<TbllabelMaster>()
                .GetByConditionAsync(m => m.Id == id, q => q.Include(m => m.Tbllabels));
            if (entity == null)
                return ApiResponseDto<bool>.ErrorResponse("Master not found", 404);

            if (entity.Tbllabels.Any())
            {
                _unitOfWork.Repository<Tbllabel>().DeleteRange(entity.Tbllabels);
            }
            _unitOfWork.Repository<TbllabelMaster>().Delete(entity);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponseDto<bool>.SuccessResponse(true, "Master deleted");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting label master {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to delete master");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<TbllabelDto>>> GetLabelsByMasterAsync(int masterId)
    {
        try
        {
            var labels = await _unitOfWork.Repository<Tbllabel>()
                .GetAllByConditionAsync(l => l.LabelMasterId == masterId);
            var dtos = _mapper.Map<IEnumerable<TbllabelDto>>(labels);
            return ApiResponseDto<IEnumerable<TbllabelDto>>.SuccessResponse(dtos, "Labels retrieved");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting labels by master {MasterId}", masterId);
            return ApiResponseDto<IEnumerable<TbllabelDto>>.ErrorResponse("Failed to get labels");
        }
    }

    public async Task<ApiResponseDto<TbllabelDto>> GetLabelByIdAsync(int id)
    {
        try
        {
            var label = await _unitOfWork.Repository<Tbllabel>().GetByIdAsync(id);
            if (label == null)
                return ApiResponseDto<TbllabelDto>.ErrorResponse("Label not found", 404);
            var dto = _mapper.Map<TbllabelDto>(label);
            return ApiResponseDto<TbllabelDto>.SuccessResponse(dto, "Label retrieved");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting label {Id}", id);
            return ApiResponseDto<TbllabelDto>.ErrorResponse("Failed to get label");
        }
    }

    public async Task<ApiResponseDto<TbllabelDto>> CreateLabelAsync(CreateTbllabelDto createDto)
    {
        try
        {
            var masterExists = await _unitOfWork.Repository<TbllabelMaster>()
                .ExistsAsync(m => m.Id == createDto.LabelMasterId);
            if (!masterExists)
                return ApiResponseDto<TbllabelDto>.ErrorResponse("Parent master not found", 404);

            var entity = _mapper.Map<Tbllabel>(createDto);
            entity.CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            await _unitOfWork.Repository<Tbllabel>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            var dto = _mapper.Map<TbllabelDto>(entity);
            return ApiResponseDto<TbllabelDto>.SuccessResponse(dto, "Label created");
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
            var entity = await _unitOfWork.Repository<Tbllabel>().GetByIdAsync(id);
            if (entity == null)
                return ApiResponseDto<TbllabelDto>.ErrorResponse("Label not found", 404);

            _mapper.Map(updateDto, entity);
            entity.UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            _unitOfWork.Repository<Tbllabel>().Update(entity);
            await _unitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<TbllabelDto>(entity);
            return ApiResponseDto<TbllabelDto>.SuccessResponse(dto, "Label updated");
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
            var entity = await _unitOfWork.Repository<Tbllabel>().GetByIdAsync(id);
            if (entity == null)
                return ApiResponseDto<bool>.ErrorResponse("Label not found", 404);
            _unitOfWork.Repository<Tbllabel>().Delete(entity);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponseDto<bool>.SuccessResponse(true, "Label deleted");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting label {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to delete label");
        }
    }
}


