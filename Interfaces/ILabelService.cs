using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface ILabelService
{
    Task<ApiResponseDto<IEnumerable<TbllabelDto>>> GetLabelsByMasterAsync(int masterId);
    Task<ApiResponseDto<IEnumerable<TbllabelDto>>> GetAllAsync();
    Task<ApiResponseDto<TbllabelDto>> GetLabelByIdAsync(int id);
    Task<ApiResponseDto<TbllabelDto>> CreateLabelAsync(CreateTbllabelDto createDto);
    Task<ApiResponseDto<TbllabelDto>> UpdateLabelAsync(int id, UpdateTbllabelDto updateDto);
    Task<ApiResponseDto<bool>> DeleteLabelAsync(int id);
}
