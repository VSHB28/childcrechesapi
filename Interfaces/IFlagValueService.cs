using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface IFlagValueService
{
    // Basic CRUD operations
    Task<ApiResponseDto<FlagValueDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetAllAsync();
    Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetAllPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<FlagValueDto>> CreateAsync(CreateFlagValueDto createDto);
    Task<ApiResponseDto<FlagValueDto>> UpdateAsync(int id, UpdateFlagValueDto updateDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    
    // Flag-specific operations (updated to use FlagId)
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetByFlagIdAsync(int flagId);
    Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetByFlagIdPaginatedAsync(int flagId, PaginationDto pagination);
    Task<ApiResponseDto<FlagValueListDto>> GetFlagWithValuesAsync(int flagId);
    Task<ApiResponseDto<IEnumerable<FlagValueListDto>>> GetAllFlagsWithValuesAsync();
    
    // Active/non-deleted values
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveValuesAsync();
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveValuesByFlagIdAsync(int flagId);
    
    // Sequence management
    Task<ApiResponseDto<bool>> UpdateSequenceAsync(int id, int sequence);
    Task<ApiResponseDto<bool>> ReorderValuesAsync(int flagId, List<int> orderedIds);
    
    // Combined API operations
    Task<ApiResponseDto<IEnumerable<CombinedFlagDto>>> GetAllCombinedFlagsAsync();
    Task<ApiResponseDto<PaginatedResponseDto<CombinedFlagDto>>> GetAllCombinedFlagsPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<CombinedFlagDto>> GetCombinedFlagByIdAsync(int flagId);
    Task<ApiResponseDto<CombinedFlagDto>> CreateCombinedFlagAsync(CreateCombinedFlagDto createDto);
    Task<ApiResponseDto<CombinedFlagDto>> UpdateCombinedFlagAsync(int flagId, UpdateCombinedFlagDto updateDto);
    Task<ApiResponseDto<bool>> DeleteCombinedFlagAsync(int flagId);
    Task<ApiResponseDto<IEnumerable<CombinedFlagDto>>> GetActiveCombinedFlagsAsync();
}
