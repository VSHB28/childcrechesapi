using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Data;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace ChildCreches.Services;

public class TblUsersGeographyService : BaseService<TblUsersGeography, TblUsersGeographyDto, CreateTblUsersGeographyDto, UpdateTblUsersGeographyDto>, ITblUsersGeographyService
{
    private readonly IUnitOfWork _unitOfWork;

    public TblUsersGeographyService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<TblUsersGeographyService> logger)
        : base(unitOfWork.Repository<TblUsersGeography>(), mapper, logger)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponseDto<TblUsersGeographyDto>> GetByIdAsync(int id)
    {
        return await base.GetByIdAsync(id, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetAllAsync()
    {
        return await base.GetAllAsync(IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<TblUsersGeographyDto>>> GetAllPaginatedAsync(PaginationDto pagination)
    {
        return await base.GetAllPaginatedAsync(pagination, null, IncludeNavigationProperties);
    }

    public override async Task<ApiResponseDto<TblUsersGeographyDto>> CreateAsync(CreateTblUsersGeographyDto createDto)
    {
        try
        {
            // Validate foreign key references
            var validationErrors = await ValidateForeignKeysAsync(createDto);
            if (validationErrors.Any())
            {
                return ApiResponseDto<TblUsersGeographyDto>.ErrorResponse($"Validation failed: {string.Join(", ", validationErrors)}", 400);
            }

            var entity = _mapper.Map<TblUsersGeography>(createDto);
            entity.CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            await _repository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            // Reload with navigation properties
            var createdMapping = await _repository.GetByIdWithIncludeAsync(entity.MappingId, IncludeNavigationProperties);
            if (createdMapping == null)
            {
                return ApiResponseDto<TblUsersGeographyDto>.ErrorResponse("Failed to retrieve created mapping", 500);
            }

            var mappingDto = _mapper.Map<TblUsersGeographyDto>(createdMapping);
            return ApiResponseDto<TblUsersGeographyDto>.SuccessResponse(mappingDto, "User geography mapping created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user geography mapping. UserId: {UserId}, StateId: {StateId}, DistrictId: {DistrictId}, BlockId: {BlockId}, GpId: {GpId}, VillageId: {VillageId}, CenterId: {CenterId}", 
                createDto.UserId, createDto.StateId, createDto.DistrictId, createDto.BlockId, createDto.GpId, createDto.VillageId, createDto.CenterId);
            return ApiResponseDto<TblUsersGeographyDto>.ErrorResponse($"Error creating user geography mapping: {ex.Message}", 500);
        }
    }

    public override async Task<ApiResponseDto<TblUsersGeographyDto>> UpdateAsync(int id, UpdateTblUsersGeographyDto updateDto)
    {
        var result = await base.UpdateAsync(id, updateDto);
        if (result.Success)
        {
            await _unitOfWork.SaveChangesAsync();
            // Reload with navigation properties
            var updatedMapping = await _repository.GetByIdWithIncludeAsync(id, IncludeNavigationProperties);
            return ApiResponseDto<TblUsersGeographyDto>.SuccessResponse(_mapper.Map<TblUsersGeographyDto>(updatedMapping), result.Message, result.StatusCode);
        }
        return result;
    }

    public override async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Mapping not found", 404);
            }

            entity.IsActive = false;
            entity.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            entity.UpdatedBy = null;

            _repository.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Mapping deactivated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error soft-deleting mapping {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Failed to deactivate mapping");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetActiveMappingsAsync()
    {
        return await base.FindAsync(m => m.IsActive == true, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetInactiveMappingsAsync()
    {
        return await base.FindAsync(m => m.IsActive == false, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByStatusAsync(bool isActive)
    {
        return await base.FindAsync(m => m.IsActive == isActive, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByUserAsync(int userId)
    {
        return await base.FindAsync(m => m.UserId == userId, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByUserAndStatusAsync(int userId, bool isActive)
    {
        return await base.FindAsync(m => m.UserId == userId && m.IsActive == isActive, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByStateAsync(int stateId)
    {
        return await base.FindAsync(m => m.StateId == stateId, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByDistrictAsync(int districtId)
    {
        return await base.FindAsync(m => m.DistrictId == districtId, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByBlockAsync(int blockId)
    {
        return await base.FindAsync(m => m.BlockId == blockId, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByGpAsync(int gpId)
    {
        return await base.FindAsync(m => m.GpId == gpId, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByVillageAsync(int villageId)
    {
        return await base.FindAsync(m => m.VillageId == villageId, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByCenterAsync(int centerId)
    {
        return await base.FindAsync(m => m.CenterId == centerId, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByCenterAndStatusAsync(int centerId, bool isActive)
    {
        return await base.FindAsync(m => m.CenterId == centerId && m.IsActive == isActive, IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> SearchMappingsAsync(string searchTerm)
    {
        return await base.FindAsync(m => 
            (m.User != null && m.User.UserName != null && m.User.UserName.Contains(searchTerm)) ||
            (m.State != null && m.State.StateName != null && m.State.StateName.Contains(searchTerm)) ||
            (m.District != null && m.District.DistrictName != null && m.District.DistrictName.Contains(searchTerm)) ||
            (m.Block != null && m.Block.BlockName != null && m.Block.BlockName.Contains(searchTerm)) ||
            (m.Gp != null && m.Gp.GpName != null && m.Gp.GpName.Contains(searchTerm)) ||
            (m.Village != null && m.Village.VillageName != null && m.Village.VillageName.Contains(searchTerm)) ||
            (m.Center != null && m.Center.CentreName != null && m.Center.CentreName.Contains(searchTerm)),
            IncludeNavigationProperties);
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyListDto>>> GetMappingsListAsync()
    {
        try
        {
            var mappings = await _repository.GetAllWithIncludeAsync(IncludeNavigationProperties);
            var mappingListDtos = _mapper.Map<IEnumerable<TblUsersGeographyListDto>>(mappings);
            return ApiResponseDto<IEnumerable<TblUsersGeographyListDto>>.SuccessResponse(mappingListDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving mappings list");
            return ApiResponseDto<IEnumerable<TblUsersGeographyListDto>>.ErrorResponse("Error retrieving mappings list", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByLocationHierarchyAsync(int? stateId, int? districtId, int? blockId, int? gpId, int? villageId)
    {
        try
        {
            var mappings = await _repository.FindAsync(m => 
                (!stateId.HasValue || m.StateId == stateId.Value) &&
                (!districtId.HasValue || m.DistrictId == districtId.Value) &&
                (!blockId.HasValue || m.BlockId == blockId.Value) &&
                (!gpId.HasValue || m.GpId == gpId.Value) &&
                (!villageId.HasValue || m.VillageId == villageId.Value));

            var mappingDtos = _mapper.Map<IEnumerable<TblUsersGeographyDto>>(mappings);
            return ApiResponseDto<IEnumerable<TblUsersGeographyDto>>.SuccessResponse(mappingDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving mappings by location hierarchy");
            return ApiResponseDto<IEnumerable<TblUsersGeographyDto>>.ErrorResponse("Error retrieving mappings by location hierarchy", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByUserAndLocationAsync(int userId, int? stateId, int? districtId, int? blockId, int? gpId, int? villageId)
    {
        try
        {
            var mappings = await _repository.FindAsync(m => 
                m.UserId == userId &&
                (!stateId.HasValue || m.StateId == stateId.Value) &&
                (!districtId.HasValue || m.DistrictId == districtId.Value) &&
                (!blockId.HasValue || m.BlockId == blockId.Value) &&
                (!gpId.HasValue || m.GpId == gpId.Value) &&
                (!villageId.HasValue || m.VillageId == villageId.Value));

            var mappingDtos = _mapper.Map<IEnumerable<TblUsersGeographyDto>>(mappings);
            return ApiResponseDto<IEnumerable<TblUsersGeographyDto>>.SuccessResponse(mappingDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving mappings by user and location");
            return ApiResponseDto<IEnumerable<TblUsersGeographyDto>>.ErrorResponse("Error retrieving mappings by user and location", 500);
        }
    }

    /// <summary>
    /// Helper method to include navigation properties
    /// </summary>
    private static Func<IQueryable<TblUsersGeography>, IIncludableQueryable<TblUsersGeography, object?>> IncludeNavigationProperties => query => query
        .Include(m => m.User)
        .Include(m => m.State)
        .Include(m => m.District)
        .Include(m => m.Block)
        .Include(m => m.Gp)
        .Include(m => m.Village)
        .Include(m => m.Center);

    /// <summary>
    /// Validates foreign key references before creating a new mapping
    /// </summary>
    private async Task<List<string>> ValidateForeignKeysAsync(CreateTblUsersGeographyDto createDto)
    {
        var errors = new List<string>();

        // Validate UserId
        if (createDto.UserId > 0)
        {
            var userRepo = _unitOfWork.Repository<TblUser>();
            var userExists = await userRepo.ExistsAsync(u => u.UserId == createDto.UserId);
            if (!userExists)
            {
                errors.Add($"User with ID {createDto.UserId} does not exist");
            }
        }

        // Validate StateId
        if (createDto.StateId.HasValue && createDto.StateId.Value > 0)
        {
            var stateRepo = _unitOfWork.Repository<LocationState>();
            var stateExists = await stateRepo.ExistsAsync(s => s.StateId == createDto.StateId.Value);
            if (!stateExists)
            {
                errors.Add($"State with ID {createDto.StateId} does not exist");
            }
        }

        // Validate DistrictId
        if (createDto.DistrictId.HasValue && createDto.DistrictId.Value > 0)
        {
            var districtRepo = _unitOfWork.Repository<LocationDistrict>();
            var districtExists = await districtRepo.ExistsAsync(d => d.DistrictId == createDto.DistrictId.Value);
            if (!districtExists)
            {
                errors.Add($"District with ID {createDto.DistrictId} does not exist");
            }
        }

        // Validate BlockId
        if (createDto.BlockId.HasValue && createDto.BlockId.Value > 0)
        {
            var blockRepo = _unitOfWork.Repository<LocationBlock>();
            var blockExists = await blockRepo.ExistsAsync(b => b.BlockId == createDto.BlockId.Value);
            if (!blockExists)
            {
                errors.Add($"Block with ID {createDto.BlockId} does not exist");
            }
        }

        // Validate GpId (required)
        var gpRepo = _unitOfWork.Repository<LocationGp>();
        var gpExists = await gpRepo.ExistsAsync(g => g.GpId == createDto.GpId);
        if (!gpExists)
        {
            errors.Add($"GP with ID {createDto.GpId} does not exist");
        }

        // Validate VillageId (required)
        var villageRepo = _unitOfWork.Repository<LocationVillage>();
        var villageExists = await villageRepo.ExistsAsync(v => v.VillageId == createDto.VillageId);
        if (!villageExists)
        {
            errors.Add($"Village with ID {createDto.VillageId} does not exist");
        }

        // Validate CenterId (required)
        var centerRepo = _unitOfWork.Repository<CenterStructure>();
        var centerExists = await centerRepo.ExistsAsync(c => c.CentreId == createDto.CenterId);
        if (!centerExists)
        {
            errors.Add($"Center with ID {createDto.CenterId} does not exist");
        }

        return errors;
    }
}
