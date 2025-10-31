using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace ChildCreches.Services;

public class CenterStructureService : BaseService<CenterStructure, CenterStructureDto, CreateCenterStructureDto, UpdateCenterStructureDto>, ICenterStructureService
{
    private readonly IUnitOfWork _unitOfWork;

    public CenterStructureService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CenterStructureService> logger)
        : base(unitOfWork.Repository<CenterStructure>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<CenterStructureDto>> GetByIdAsync(int id)
    {
        try
        {
            var entity = await _repository.GetByIdWithIncludeAsync(id, IncludeNavigationProperties);
            if (entity == null || entity.IsDeleted)
            {
                return ApiResponseDto<CenterStructureDto>.ErrorResponse("Center not found", 404);
            }
            var dto = _mapper.Map<CenterStructureDto>(entity);
            return ApiResponseDto<CenterStructureDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving center {Id}", id);
            return ApiResponseDto<CenterStructureDto>.ErrorResponse("Error retrieving center", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetAllAsync()
    {
        return await base.FindAsync(c => !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<CenterStructureDto>>> GetAllPaginatedAsync(PaginationDto pagination)
    {
        return await base.GetAllPaginatedAsync(pagination, c => !c.IsDeleted, IncludeNavigationProperties);
    }

    public override async Task<ApiResponseDto<CenterStructureDto>> CreateAsync(CreateCenterStructureDto createDto)
    {
        try
        {
            var entity = _mapper.Map<CenterStructure>(createDto);
            await _repository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            // Now reload with navigation properties using the auto-generated CentreId
            var createdCenter = await _repository.GetByIdWithIncludeAsync(entity.CentreId, IncludeNavigationProperties);
            if (createdCenter == null)
            {
                return ApiResponseDto<CenterStructureDto>.ErrorResponse("Failed to retrieve created center", 500);
            }

            var centerDto = _mapper.Map<CenterStructureDto>(createdCenter);
            return ApiResponseDto<CenterStructureDto>.SuccessResponse(centerDto, "Center created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating center");
            return ApiResponseDto<CenterStructureDto>.ErrorResponse("Error creating center", 500);
        }
    }

    public override async Task<ApiResponseDto<CenterStructureDto>> UpdateAsync(int id, UpdateCenterStructureDto updateDto)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted)
            {
                return ApiResponseDto<CenterStructureDto>.ErrorResponse("Center not found", 404);
            }

            _mapper.Map(updateDto, entity);
            
            // Explicitly handle IsActive if provided
            if (updateDto.IsActive.HasValue)
            {
                entity.IsActive = updateDto.IsActive.Value;
            }
            
            entity.LastUpdatedDate = DateOnly.FromDateTime(DateTime.UtcNow);
            _repository.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            // Reload with navigation properties
            var updatedCenter = await _repository.GetByIdWithIncludeAsync(id, IncludeNavigationProperties);
            return ApiResponseDto<CenterStructureDto>.SuccessResponse(_mapper.Map<CenterStructureDto>(updatedCenter), "Center updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating center {Id}", id);
            return ApiResponseDto<CenterStructureDto>.ErrorResponse("Error updating center", 500);
        }
    }

    public override async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Center not found", 404);
            }

            // Soft delete - set IsDeleted to true
            entity.IsDeleted = true;
            entity.IsActive = false;
            entity.LastUpdatedDate = DateOnly.FromDateTime(DateTime.UtcNow);

            _repository.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Center deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error soft-deleting center {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to delete center");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetActiveCentersAsync()
    {
        return await base.FindAsync(c => c.IsActive && !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetInactiveCentersAsync()
    {
        return await base.FindAsync(c => !c.IsActive && !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByStatusAsync(string status)
    {
        return await base.FindAsync(c => c.CentreStatus == status && !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByStateAsync(int stateId)
    {
        return await base.FindAsync(c => c.StateId == stateId && !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByDistrictAsync(int districtId)
    {
        return await base.FindAsync(c => c.DistrictId == districtId && !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByBlockAsync(int blockId)
    {
        return await base.FindAsync(c => c.BlockId == blockId && !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByVillageAsync(int villageId)
    {
        return await base.FindAsync(c => c.VillageId == villageId && !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByPartnerAsync(int partnerId)
    {
        return await base.FindAsync(c => c.PartnerId == partnerId && !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> SearchCentersAsync(string searchTerm)
    {
        return await base.FindAsync(c => (c.CentreName!.Contains(searchTerm) || c.CentreCode!.Contains(searchTerm)) && !c.IsDeleted, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureListDto>>> GetCentersListAsync()
    {
        try
        {
            var centers = await _repository.FindWithIncludeAsync(c => !c.IsDeleted, IncludeNavigationProperties);
            var centerListDtos = _mapper.Map<IEnumerable<CenterStructureListDto>>(centers);
            return ApiResponseDto<IEnumerable<CenterStructureListDto>>.SuccessResponse(centerListDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving centers list");
            return ApiResponseDto<IEnumerable<CenterStructureListDto>>.ErrorResponse("Error retrieving centers list", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByCapacityRangeAsync(int minCapacity, int maxCapacity)
    {
        return await base.FindAsync(c => c.CenterCapacity >= minCapacity && c.CenterCapacity <= maxCapacity && !c.IsDeleted, IncludeNavigationProperties);
    }

    /// <summary>
    /// Helper method to include navigation properties
    /// </summary>
    private static Func<IQueryable<CenterStructure>, IIncludableQueryable<CenterStructure, object?>> IncludeNavigationProperties => query => query
        .Include(c => c.State)
        .Include(c => c.District)
        .Include(c => c.Block)
        .Include(c => c.Gp)
        .Include(c => c.Village)
        .Include(c => c.Partner);
}