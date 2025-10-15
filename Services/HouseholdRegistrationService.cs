using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ChildCreches.Services;

public class HouseholdRegistrationService : BaseService<TblHouseholdRegistration, HouseholdRegistrationDto, CreateHouseholdRegistrationDto, UpdateHouseholdRegistrationDto>, IHouseholdRegistrationService
{
    private readonly IUnitOfWork _unitOfWork;

    public HouseholdRegistrationService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<HouseholdRegistrationService> logger)
        : base(unitOfWork.Repository<TblHouseholdRegistration>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>> GetAllAsync()
    {
        var entities = await _repository.GetAllWithIncludeAsync(q => q
            .Include(h => h.State)
            .Include(h => h.District)
            .Include(h => h.Block)
            .Include(h => h.GramPanchayatNavigation)
            .Include(h => h.VillageNavigation));

        // Filter out deleted records
        var filteredEntities = entities.Where(h => h.IsDeleted != true);
        var result = _mapper.Map<IEnumerable<HouseholdRegistrationDto>>(filteredEntities);
        return ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>.SuccessResponse(result);
    }

    public async Task<ApiResponseDto<HouseholdRegistrationDto>> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdWithIncludeAsync(id, q => q
            .Include(h => h.State)
            .Include(h => h.District)
            .Include(h => h.Block)
            .Include(h => h.GramPanchayatNavigation)
            .Include(h => h.VillageNavigation));

        if (entity == null || entity.IsDeleted == true)
            return ApiResponseDto<HouseholdRegistrationDto>.ErrorResponse("Household registration not found", 404);

        var result = _mapper.Map<HouseholdRegistrationDto>(entity);
        return ApiResponseDto<HouseholdRegistrationDto>.SuccessResponse(result);
    }

    public async Task<ApiResponseDto<HouseholdRegistrationDto>> CreateAsync(CreateHouseholdRegistrationDto createDto)
    {
        try
        {
            var entity = _mapper.Map<TblHouseholdRegistration>(createDto);
            entity.CreatedAt = DateTime.UtcNow;
            entity.IsActive = true;
            entity.IsDeleted = false;

            await _unitOfWork.Repository<TblHouseholdRegistration>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var result = _mapper.Map<HouseholdRegistrationDto>(entity);
            return ApiResponseDto<HouseholdRegistrationDto>.SuccessResponse(result, "Household registration created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating household registration");
            return ApiResponseDto<HouseholdRegistrationDto>.ErrorResponse("Failed to create household registration");
        }
    }

    public async Task<ApiResponseDto<HouseholdRegistrationDto>> UpdateAsync(int id, UpdateHouseholdRegistrationDto updateDto)
    {
        try
        {
            var entity = await _unitOfWork.Repository<TblHouseholdRegistration>()
                .GetByConditionAsync(h => h.HouseholdId == id && h.IsDeleted != true);

            if (entity == null)
                return ApiResponseDto<HouseholdRegistrationDto>.ErrorResponse("Household registration not found", 404);

            _mapper.Map(updateDto, entity);
            entity.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<TblHouseholdRegistration>().Update(entity);
            await _unitOfWork.SaveChangesAsync();

            var result = _mapper.Map<HouseholdRegistrationDto>(entity);
            return ApiResponseDto<HouseholdRegistrationDto>.SuccessResponse(result, "Household registration updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating household registration {Id}", id);
            return ApiResponseDto<HouseholdRegistrationDto>.ErrorResponse("Failed to update household registration");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var entity = await _unitOfWork.Repository<TblHouseholdRegistration>()
                .GetByConditionAsync(h => h.HouseholdId == id && h.IsDeleted != true);

            if (entity == null)
                return ApiResponseDto<bool>.ErrorResponse("Household registration not found", 404);

            // Soft delete
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<TblHouseholdRegistration>().Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Household registration deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting household registration {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to delete household registration");
        }
    }

    public async Task<ApiResponseDto<object>> GetPaginatedAsync(HouseholdRegistrationSearchDto searchDto)
    {
        try
        {
            var entities = await _repository.GetPagedAsync(
                searchDto.PageNumber,
                searchDto.PageSize,
                h => h.IsDeleted != true,
                q => q
                    .Include(h => h.State)
                    .Include(h => h.District)
                    .Include(h => h.Block)
                    .Include(h => h.GramPanchayatNavigation)
                    .Include(h => h.VillageNavigation)
            );

            var totalCount = await _repository.CountAsync(h => h.IsDeleted != true);
            var mappedItems = _mapper.Map<IEnumerable<HouseholdRegistrationDto>>(entities);

            var result = new
            {
                Data = mappedItems,
                TotalCount = totalCount,
                PageNumber = searchDto.PageNumber,
                PageSize = searchDto.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / searchDto.PageSize)
            };

            return ApiResponseDto<object>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paginated household registrations");
            return ApiResponseDto<object>.ErrorResponse("Failed to retrieve household registrations");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>> SearchAsync(HouseholdRegistrationSearchDto searchDto)
    {
        try
        {
            var entities = await _repository.GetAllWithIncludeAsync(q => q
                .Include(h => h.State)
                .Include(h => h.District)
                .Include(h => h.Block)
                .Include(h => h.GramPanchayatNavigation)
                .Include(h => h.VillageNavigation));

            // Filter out deleted records
            var filteredEntities = entities.Where(h => h.IsDeleted != true);
            var result = _mapper.Map<IEnumerable<HouseholdRegistrationDto>>(filteredEntities);
            return ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching household registrations");
            return ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>.ErrorResponse("Failed to search household registrations");
        }
    }

}
