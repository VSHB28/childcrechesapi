using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface IMstFlagService
{
    // Basic CRUD operations for MstFlag
    Task<ApiResponseDto<MstFlagDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetAllAsync();
    Task<ApiResponseDto<PaginatedResponseDto<MstFlagDto>>> GetAllPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<MstFlagDto>> CreateAsync(CreateMstFlagDto createDto);
    Task<ApiResponseDto<MstFlagDto>> UpdateAsync(int id, UpdateMstFlagDto updateDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    
    // Active/inactive operations
    Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetActiveFlagsAsync();
    Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetInactiveFlagsAsync();
    
    // Flag with values operations
    Task<ApiResponseDto<MstFlagWithValuesDto>> GetFlagWithValuesAsync(int flagId);
    Task<ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>> GetAllFlagsWithValuesAsync();
    Task<ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>> GetAllFlagsWithValuesPaginatedAsync(PaginationDto pagination);
    
    // Combined operations (Create/Update flag with values)
    Task<ApiResponseDto<MstFlagWithValuesDto>> CreateFlagWithValuesAsync(CreateMstFlagWithValuesDto createDto);
    Task<ApiResponseDto<MstFlagWithValuesDto>> UpdateFlagWithValuesAsync(int flagId, UpdateMstFlagWithValuesDto updateDto);
    Task<ApiResponseDto<bool>> DeleteFlagWithValuesAsync(int flagId);
    
    // Search and filter operations
    Task<ApiResponseDto<IEnumerable<MstFlagDto>>> SearchFlagsAsync(string searchTerm);
    Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetFlagsByStatusAsync(bool isActive);
}
