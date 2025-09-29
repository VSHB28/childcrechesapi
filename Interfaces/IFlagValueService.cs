using ChildApp_BRD.DTOs;

namespace ChildApp_BRD.Interfaces;

public interface IFlagValueService
{
    // Basic CRUD operations
    Task<ApiResponseDto<FlagValueDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetAllAsync();
    Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetAllPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<FlagValueDto>> CreateAsync(CreateFlagValueDto createDto);
    Task<ApiResponseDto<FlagValueDto>> UpdateAsync(int id, UpdateFlagValueDto updateDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    
    // Flag-specific operations
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetByFlagCodeAsync(int flagCode);
    Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetByFlagCodePaginatedAsync(int flagCode, PaginationDto pagination);
    Task<ApiResponseDto<FlagValueListDto>> GetFlagWithValuesAsync(int flagCode);
    Task<ApiResponseDto<IEnumerable<FlagValueListDto>>> GetAllFlagsWithValuesAsync();
    
    // Active/non-deleted values
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveValuesAsync();
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveValuesByFlagCodeAsync(int flagCode);
    
    // Sequence management
    Task<ApiResponseDto<bool>> UpdateSequenceAsync(int id, int sequence);
    Task<ApiResponseDto<bool>> ReorderValuesAsync(int flagCode, List<int> orderedIds);
}
