using ChildApp_BRD.DTOs;

namespace ChildApp_BRD.Interfaces;

public interface IFlagValueMlService
{
    // Basic CRUD operations
    Task<ApiResponseDto<FlagValueMlDto>> GetByIdAsync(int id);
    Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetAllAsync();
    Task<ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>> GetAllPaginatedAsync(PaginationDto pagination);
    Task<ApiResponseDto<FlagValueMlDto>> CreateAsync(CreateFlagValueMlDto createDto);
    Task<ApiResponseDto<FlagValueMlDto>> UpdateAsync(int id, UpdateFlagValueMlDto updateDto);
    Task<ApiResponseDto<bool>> DeleteAsync(int id);
    
    // Flag value specific operations
    Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetByFlagValueIdAsync(int flagValueId);
    Task<ApiResponseDto<FlagValueMlGroupDto>> GetTranslationsGroupedAsync(int flagValueId);
    
    // Language specific operations
    Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetByLanguageCodeAsync(int languageCode);
    Task<ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>> GetByLanguageCodePaginatedAsync(int languageCode, PaginationDto pagination);
    Task<ApiResponseDto<LanguageSpecificFlagDto>> GetLanguageSpecificFlagsAsync(int languageCode);
    
    // Flag code specific operations
    Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetByFlagCodeAndLanguageAsync(int flagCode, int languageCode);
    Task<ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>> GetByFlagCodeAndLanguagePaginatedAsync(int flagCode, int languageCode, PaginationDto pagination);
    
    // Bulk operations
    Task<ApiResponseDto<bool>> CreateBulkTranslationsAsync(BulkTranslationDto bulkDto);
    Task<ApiResponseDto<bool>> UpdateBulkTranslationsAsync(BulkTranslationDto bulkDto);
    Task<ApiResponseDto<bool>> DeleteTranslationsByLanguageAsync(int languageCode);
    Task<ApiResponseDto<bool>> DeleteTranslationsByFlagValueAsync(int flagValueId);
    
    // Utility operations
    Task<ApiResponseDto<IEnumerable<int>>> GetAvailableLanguagesAsync();
    Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetMissingTranslationsAsync(int languageCode);
    Task<ApiResponseDto<bool>> ValidateTranslationAsync(int flagValueId, int languageCode);
}