using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface ICenterStructureService
{
    // Basic CRUD operations
    Task<ApiResponseDto<CenterStructureDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetAllAsync();
    Task<ApiResponseDto<PaginatedResponseDto<CenterStructureDto>>> GetAllPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<CenterStructureDto>> CreateAsync(CreateCenterStructureDto createDto);
    Task<ApiResponseDto<CenterStructureDto>> UpdateAsync(int id, UpdateCenterStructureDto updateDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    
    // Status-based operations
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetActiveCentersAsync();
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetInactiveCentersAsync();
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByStatusAsync(string status);
    
    // Location-based operations
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByStateAsync(int stateId);
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByDistrictAsync(int districtId);
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByBlockAsync(int blockId);
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByVillageAsync(int villageId);
    
    // Partner-based operations
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByPartnerAsync(int partnerId);
    
    // Search operations
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> SearchCentersAsync(string searchTerm);
    Task<ApiResponseDto<IEnumerable<CenterStructureListDto>>> GetCentersListAsync();
    
    // Capacity-based operations
    Task<ApiResponseDto<IEnumerable<CenterStructureDto>>> GetCentersByCapacityRangeAsync(int minCapacity, int maxCapacity);
}