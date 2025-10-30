using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface IMstFlagService
{
    Task<ApiResponseDto<IEnumerable<MstFlagDto>>> GetFlagsAsync();
    Task<ApiResponseDto<PaginatedResponseDto<MstFlagDto>>> GetFlagsPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<MstFlagDto>> GetFlagByIdAsync(int id);
    Task<ApiResponseDto<MstFlagDto>> CreateFlagAsync(CreateMstFlagDto createDto);
    Task<ApiResponseDto<MstFlagDto>> UpdateFlagAsync(int id, UpdateMstFlagDto updateDto);
    Task<ApiResponseDto<bool>> DeleteFlagAsync(int id);
    
    // New methods for nested JSON structure
    Task<ApiResponseDto<MstFlagWithValuesDto>> GetFlagWithValuesByIdAsync(int id);
    Task<ApiResponseDto<MstFlagWithValuesDto>> GetFlagWithValuesByNameAsync(string flagName);
    Task<ApiResponseDto<IEnumerable<MstFlagWithValuesDto>>> GetAllFlagsWithValuesAsync();
    Task<ApiResponseDto<PaginatedResponseDto<MstFlagWithValuesDto>>> GetAllFlagsWithValuesPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<MstFlagWithValuesDto>> CreateFlagWithValuesAsync(CreateMstFlagWithValuesDto createDto);
    Task<ApiResponseDto<MstFlagWithValuesDto>> UpdateFlagWithValuesAsync(int id, UpdateMstFlagWithValuesDto updateDto);
    Task<ApiResponseDto<bool>> DeleteFlagWithValuesAsync(int id);
}