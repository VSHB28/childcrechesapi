using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface IFlagValueService
{
    // Basic CRUD operations
    Task<ApiResponseDto<FlagValueDto>> GetFlagValueByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetAllFlagValuesAsync();
    Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetAllFlagValuesPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<FlagValueDto>> CreateFlagValueAsync(CreateFlagValueDto createDto);
    Task<ApiResponseDto<FlagValueDto>> UpdateFlagValueAsync(int id, UpdateFlagValueDto updateDto);
    Task<ApiResponseDto<bool>> DeleteFlagValueAsync(int id);

    // Flag-specific operations
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetFlagValuesByFlagIdAsync(int flagId);
    Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetFlagValuesByFlagIdPaginatedAsync(int flagId, PaginationDto pagination);
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveFlagValuesAsync();
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveFlagValuesByFlagIdAsync(int flagId);

    // Sequence management
    Task<ApiResponseDto<bool>> UpdateSequenceAsync(int id, int sequence);
    Task<ApiResponseDto<bool>> ReorderValuesAsync(int flagId, List<int> orderedIds);

    // Bulk operations
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> CreateFlagValuesBulkAsync(IEnumerable<CreateFlagValueDto> items);
    Task<ApiResponseDto<IEnumerable<FlagValueDto>>> UpsertFlagValuesBulkAsync(IEnumerable<CreateFlagValueDto> items);
}
