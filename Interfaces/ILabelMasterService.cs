using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface ILabelMasterService
{
    Task<ApiResponseDto<IEnumerable<TbllabelMasterDto>>> GetMastersAsync();
    Task<ApiResponseDto<TbllabelMasterDto>> GetMasterByIdAsync(int id);
    Task<ApiResponseDto<TbllabelMasterDto>> CreateMasterAsync(CreateTbllabelMasterDto createDto);
    Task<ApiResponseDto<TbllabelMasterDto>> UpdateMasterAsync(int id, UpdateTbllabelMasterDto updateDto);
    Task<ApiResponseDto<bool>> DeleteMasterAsync(int id);
}
