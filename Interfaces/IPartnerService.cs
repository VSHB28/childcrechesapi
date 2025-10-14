using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface IPartnerService
{
    Task<ApiResponseDto<IEnumerable<PartnerDto>>> GetAllAsync();
    Task<ApiResponseDto<PartnerDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<PartnerDto>> CreateAsync(CreatePartnerDto createDto);
    Task<ApiResponseDto<PartnerDto>> UpdateAsync(int id, UpdatePartnerDto updateDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);

    Task<ApiResponseDto<PaginatedResponseDto<PartnerDto>>> GetAllAsync(
        PaginationDto pagination,
        int? patnerType,
        string? isActive,
        string? search,
        DateTime? createdFrom,
        DateTime? createdTo);

    Task<ApiResponseDto<IEnumerable<PartnerDto>>> GetCentreStatusOneAsync();
}

