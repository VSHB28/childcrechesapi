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
}