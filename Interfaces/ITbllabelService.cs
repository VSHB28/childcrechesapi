using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface ITbllabelService
{
    // Masters
    Task<ApiResponseDto<IEnumerable<TbllabelMasterDto>>> GetMastersAsync();
    Task<ApiResponseDto<TbllabelMasterDto>> GetMasterByIdAsync(int id);
    Task<ApiResponseDto<TbllabelMasterDto>> CreateMasterAsync(CreateTbllabelMasterDto createDto);
    Task<ApiResponseDto<TbllabelMasterDto>> UpdateMasterAsync(int id, UpdateTbllabelMasterDto updateDto);
    Task<ApiResponseDto<bool>> DeleteMasterAsync(int id);

    // Labels
    Task<ApiResponseDto<IEnumerable<TbllabelDto>>> GetLabelsByMasterAsync(int masterId);
    Task<ApiResponseDto<TbllabelDto>> GetLabelByIdAsync(int id);
    Task<ApiResponseDto<TbllabelDto>> CreateLabelAsync(CreateTbllabelDto createDto);
    Task<ApiResponseDto<TbllabelDto>> UpdateLabelAsync(int id, UpdateTbllabelDto updateDto);
    Task<ApiResponseDto<bool>> DeleteLabelAsync(int id);
}


