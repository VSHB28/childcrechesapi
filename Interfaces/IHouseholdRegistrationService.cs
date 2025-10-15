using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface IHouseholdRegistrationService
{
    Task<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>> GetAllAsync();
    Task<ApiResponseDto<HouseholdRegistrationDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<HouseholdRegistrationDto>> CreateAsync(CreateHouseholdRegistrationDto createDto);
    Task<ApiResponseDto<HouseholdRegistrationDto>> UpdateAsync(int id, UpdateHouseholdRegistrationDto updateDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    Task<ApiResponseDto<object>> GetPaginatedAsync(HouseholdRegistrationSearchDto searchDto);
    Task<ApiResponseDto<IEnumerable<HouseholdRegistrationDto>>> SearchAsync(HouseholdRegistrationSearchDto searchDto);
}
