using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface ITblUsersGeographyService
{
    // Basic CRUD operations
    Task<ApiResponseDto<TblUsersGeographyDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetAllAsync();
    Task<ApiResponseDto<PaginatedResponseDto<TblUsersGeographyDto>>> GetAllPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<TblUsersGeographyDto>> CreateAsync(CreateTblUsersGeographyDto createDto);
    Task<ApiResponseDto<TblUsersGeographyDto>> UpdateAsync(int id, UpdateTblUsersGeographyDto updateDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);

    // Status-based operations
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetActiveMappingsAsync();
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetInactiveMappingsAsync();
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByStatusAsync(bool isActive);

    // User-based operations
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByUserAsync(int userId);
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByUserAndStatusAsync(int userId, bool isActive);

    // Location-based operations
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByStateAsync(int stateId);
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByDistrictAsync(int districtId);
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByBlockAsync(int blockId);
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByGpAsync(int gpId);
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByVillageAsync(int villageId);

    // Center-based operations
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByCenterAsync(int centerId);
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByCenterAndStatusAsync(int centerId, bool isActive);

    // Search and filter operations
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> SearchMappingsAsync(string searchTerm);
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyListDto>>> GetMappingsListAsync();

    // Geographic hierarchy operations
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByLocationHierarchyAsync(int? stateId, int? districtId, int? blockId, int? gpId, int? villageId);
    Task<ApiResponseDto<IEnumerable<TblUsersGeographyDto>>> GetMappingsByUserAndLocationAsync(int userId, int? stateId, int? districtId, int? blockId, int? gpId, int? villageId);
}
