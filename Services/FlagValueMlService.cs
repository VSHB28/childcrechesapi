using AutoMapper;
using ChildCreches.Data;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Services;

public class FlagValueMlService : IFlagValueMlService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<FlagValueMlService> _logger;

    public FlagValueMlService(ApplicationDbContext context, IMapper mapper, ILogger<FlagValueMlService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<FlagValueMlDto>> GetByIdAsync(int id)
    {
        try
        {
            var flagValueMl = await _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .FirstOrDefaultAsync(fvm => fvm.Id == id);

            if (flagValueMl == null)
            {
                return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Translation not found", 404);
            }

            var flagValueMlDto = _mapper.Map<FlagValueMlDto>(flagValueMl);
            return ApiResponseDto<FlagValueMlDto>.SuccessResponse(flagValueMlDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving translation with ID {Id}", id);
            return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Error retrieving translation", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetAllAsync()
    {
        try
        {
            var flagValueMls = await _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .OrderBy(fvm => fvm.FlagValueId)
                .ThenBy(fvm => fvm.LanguageCode)
                .ToListAsync();

            var flagValueMlDtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(flagValueMlDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all translations");
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("Error retrieving translations", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>> GetAllPaginatedAsync(PaginationDto pagination)
    {
        try
        {
            var query = _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .OrderBy(fvm => fvm.FlagValueId)
                .ThenBy(fvm => fvm.LanguageCode);

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var flagValueMls = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            var flagValueMlDtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);

            var paginatedResponse = new PaginatedResponseDto<FlagValueMlDto>
            {
                Data = flagValueMlDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.SuccessResponse(paginatedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated translations");
            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.ErrorResponse("Error retrieving translations", 500);
        }
    }

    public async Task<ApiResponseDto<FlagValueMlDto>> CreateAsync(CreateFlagValueMlDto createDto)
    {
        try
        {
            // Check if translation already exists
            var existingTranslation = await _context.FlagValueMls
                .FirstOrDefaultAsync(fvm => fvm.FlagValueId == createDto.FlagValueId && fvm.LanguageCode == createDto.LanguageCode);

            if (existingTranslation != null)
            {
                return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Translation already exists for this flag value and language", 400);
            }

            var flagValueMl = _mapper.Map<FlagValueMl>(createDto);
            flagValueMl.CreatedAt = DateTime.UtcNow;

            _context.FlagValueMls.Add(flagValueMl);
            await _context.SaveChangesAsync();

            // Reload with flag value
            var createdTranslation = await _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .FirstOrDefaultAsync(fvm => fvm.Id == flagValueMl.Id);

            var flagValueMlDto = _mapper.Map<FlagValueMlDto>(createdTranslation);
            return ApiResponseDto<FlagValueMlDto>.SuccessResponse(flagValueMlDto, "Translation created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating translation");
            return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Error creating translation", 500);
        }
    }

    public async Task<ApiResponseDto<FlagValueMlDto>> UpdateAsync(int id, UpdateFlagValueMlDto updateDto)
    {
        try
        {
            var flagValueMl = await _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .FirstOrDefaultAsync(fvm => fvm.Id == id);

            if (flagValueMl == null)
            {
                return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Translation not found", 404);
            }

            flagValueMl.TranslatedValue = updateDto.TranslatedValue;
            flagValueMl.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var flagValueMlDto = _mapper.Map<FlagValueMlDto>(flagValueMl);
            return ApiResponseDto<FlagValueMlDto>.SuccessResponse(flagValueMlDto, "Translation updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating translation with ID {Id}", id);
            return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Error updating translation", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var flagValueMl = await _context.FlagValueMls
                .FirstOrDefaultAsync(fvm => fvm.Id == id);

            if (flagValueMl == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Translation not found", 404);
            }

            _context.FlagValueMls.Remove(flagValueMl);
            await _context.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Translation deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting translation with ID {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Error deleting translation", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetByFlagValueIdAsync(int flagValueId)
    {
        try
        {
            var flagValueMls = await _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .Where(fvm => fvm.FlagValueId == flagValueId)
                .OrderBy(fvm => fvm.LanguageCode)
                .ToListAsync();

            var flagValueMlDtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(flagValueMlDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving translations for flag value ID {FlagValueId}", flagValueId);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("Error retrieving translations", 500);
        }
    }

    public async Task<ApiResponseDto<FlagValueMlGroupDto>> GetTranslationsGroupedAsync(int flagValueId)
    {
        try
        {
            var flagValue = await _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .FirstOrDefaultAsync(fv => fv.Id == flagValueId && !fv.IsDeleted);

            if (flagValue == null)
            {
                return ApiResponseDto<FlagValueMlGroupDto>.ErrorResponse("Flag value not found", 404);
            }

            var groupDto = new FlagValueMlGroupDto
            {
                FlagValueId = flagValue.Id,
                OriginalValue = flagValue.Value,
                FlagCode = flagValue.FlagCode,
                ValueId = flagValue.ValueId,
                Translations = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValue.FlagValueMls).ToList()
            };

            return ApiResponseDto<FlagValueMlGroupDto>.SuccessResponse(groupDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving grouped translations for flag value ID {FlagValueId}", flagValueId);
            return ApiResponseDto<FlagValueMlGroupDto>.ErrorResponse("Error retrieving grouped translations", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetByLanguageCodeAsync(int languageCode)
    {
        try
        {
            var flagValueMls = await _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .Where(fvm => fvm.LanguageCode == languageCode)
                .OrderBy(fvm => fvm.FlagValueId)
                .ToListAsync();

            var flagValueMlDtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(flagValueMlDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving translations for language code {LanguageCode}", languageCode);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("Error retrieving translations", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>> GetByLanguageCodePaginatedAsync(int languageCode, PaginationDto pagination)
    {
        try
        {
            var query = _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .Where(fvm => fvm.LanguageCode == languageCode)
                .OrderBy(fvm => fvm.FlagValueId);

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var flagValueMls = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            var flagValueMlDtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);

            var paginatedResponse = new PaginatedResponseDto<FlagValueMlDto>
            {
                Data = flagValueMlDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.SuccessResponse(paginatedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated translations for language code {LanguageCode}", languageCode);
            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.ErrorResponse("Error retrieving translations", 500);
        }
    }

    public async Task<ApiResponseDto<LanguageSpecificFlagDto>> GetLanguageSpecificFlagsAsync(int languageCode)
    {
        try
        {
            var flagValueMls = await _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .Where(fvm => fvm.LanguageCode == languageCode)
                .OrderBy(fvm => fvm.FlagValueId)
                .ToListAsync();

            var languageSpecificFlagDto = new LanguageSpecificFlagDto
            {
                LanguageCode = languageCode,
                FlagTranslations = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls).ToList()
            };

            return ApiResponseDto<LanguageSpecificFlagDto>.SuccessResponse(languageSpecificFlagDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving language-specific flags for language code {LanguageCode}", languageCode);
            return ApiResponseDto<LanguageSpecificFlagDto>.ErrorResponse("Error retrieving language-specific flags", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetByFlagCodeAndLanguageAsync(int flagCode, int languageCode)
    {
        try
        {
            var flagValueMls = await _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .Where(fvm => fvm.FlagValue.FlagCode == flagCode && fvm.LanguageCode == languageCode)
                .OrderBy(fvm => fvm.FlagValue.Sequence)
                .ThenBy(fvm => fvm.FlagValue.ValueId)
                .ToListAsync();

            var flagValueMlDtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(flagValueMlDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving translations for flag code {FlagCode} and language code {LanguageCode}", flagCode, languageCode);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("Error retrieving translations", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>> GetByFlagCodeAndLanguagePaginatedAsync(int flagCode, int languageCode, PaginationDto pagination)
    {
        try
        {
            var query = _context.FlagValueMls
                .Include(fvm => fvm.FlagValue)
                .Where(fvm => fvm.FlagValue.FlagCode == flagCode && fvm.LanguageCode == languageCode)
                .OrderBy(fvm => fvm.FlagValue.Sequence)
                .ThenBy(fvm => fvm.FlagValue.ValueId);

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var flagValueMls = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            var flagValueMlDtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);

            var paginatedResponse = new PaginatedResponseDto<FlagValueMlDto>
            {
                Data = flagValueMlDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.SuccessResponse(paginatedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated translations for flag code {FlagCode} and language code {LanguageCode}", flagCode, languageCode);
            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.ErrorResponse("Error retrieving translations", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> CreateBulkTranslationsAsync(BulkTranslationDto bulkDto)
    {
        try
        {
            var translations = new List<FlagValueMl>();

            foreach (var translationItem in bulkDto.Translations)
            {
                // Check if translation already exists
                var existingTranslation = await _context.FlagValueMls
                    .FirstOrDefaultAsync(fvm => fvm.FlagValueId == translationItem.FlagValueId && fvm.LanguageCode == bulkDto.LanguageCode);

                if (existingTranslation == null)
                {
                    var translation = new FlagValueMl
                    {
                        FlagValueId = translationItem.FlagValueId,
                        LanguageCode = bulkDto.LanguageCode,
                        TranslatedValue = translationItem.TranslatedValue,
                        CreatedAt = DateTime.UtcNow
                    };
                    translations.Add(translation);
                }
            }

            if (translations.Any())
            {
                _context.FlagValueMls.AddRange(translations);
                await _context.SaveChangesAsync();
            }

            return ApiResponseDto<bool>.SuccessResponse(true, $"Created {translations.Count} translations successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating bulk translations");
            return ApiResponseDto<bool>.ErrorResponse("Error creating bulk translations", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> UpdateBulkTranslationsAsync(BulkTranslationDto bulkDto)
    {
        try
        {
            var updatedCount = 0;

            foreach (var translationItem in bulkDto.Translations)
            {
                var existingTranslation = await _context.FlagValueMls
                    .FirstOrDefaultAsync(fvm => fvm.FlagValueId == translationItem.FlagValueId && fvm.LanguageCode == bulkDto.LanguageCode);

                if (existingTranslation != null)
                {
                    existingTranslation.TranslatedValue = translationItem.TranslatedValue;
                    existingTranslation.UpdatedAt = DateTime.UtcNow;
                    updatedCount++;
                }
            }

            if (updatedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return ApiResponseDto<bool>.SuccessResponse(true, $"Updated {updatedCount} translations successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating bulk translations");
            return ApiResponseDto<bool>.ErrorResponse("Error updating bulk translations", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteTranslationsByLanguageAsync(int languageCode)
    {
        try
        {
            var translations = await _context.FlagValueMls
                .Where(fvm => fvm.LanguageCode == languageCode)
                .ToListAsync();

            if (translations.Any())
            {
                _context.FlagValueMls.RemoveRange(translations);
                await _context.SaveChangesAsync();
            }

            return ApiResponseDto<bool>.SuccessResponse(true, $"Deleted {translations.Count} translations for language code {languageCode}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting translations for language code {LanguageCode}", languageCode);
            return ApiResponseDto<bool>.ErrorResponse("Error deleting translations", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteTranslationsByFlagValueAsync(int flagValueId)
    {
        try
        {
            var translations = await _context.FlagValueMls
                .Where(fvm => fvm.FlagValueId == flagValueId)
                .ToListAsync();

            if (translations.Any())
            {
                _context.FlagValueMls.RemoveRange(translations);
                await _context.SaveChangesAsync();
            }

            return ApiResponseDto<bool>.SuccessResponse(true, $"Deleted {translations.Count} translations for flag value ID {flagValueId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting translations for flag value ID {FlagValueId}", flagValueId);
            return ApiResponseDto<bool>.ErrorResponse("Error deleting translations", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<int>>> GetAvailableLanguagesAsync()
    {
        try
        {
            var languageCodes = await _context.FlagValueMls
                .Select(fvm => fvm.LanguageCode)
                .Distinct()
                .OrderBy(lc => lc)
                .ToListAsync();

            return ApiResponseDto<IEnumerable<int>>.SuccessResponse(languageCodes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving available languages");
            return ApiResponseDto<IEnumerable<int>>.ErrorResponse("Error retrieving available languages", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetMissingTranslationsAsync(int languageCode)
    {
        try
        {
            // Get all flag values that don't have translations for the specified language
            var flagValuesWithoutTranslations = await _context.FlagValues
                .Where(fv => !fv.IsDeleted && !fv.FlagValueMls.Any(fvm => fvm.LanguageCode == languageCode))
                .Select(fv => new FlagValueMlDto
                {
                    FlagValueId = fv.Id,
                    LanguageCode = languageCode,
                    TranslatedValue = fv.Value, // Use original value as default
                    FlagCode = fv.FlagCode,
                    ValueId = fv.ValueId
                })
                .ToListAsync();

            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(flagValuesWithoutTranslations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving missing translations for language code {LanguageCode}", languageCode);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("Error retrieving missing translations", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> ValidateTranslationAsync(int flagValueId, int languageCode)
    {
        try
        {
            var translation = await _context.FlagValueMls
                .FirstOrDefaultAsync(fvm => fvm.FlagValueId == flagValueId && fvm.LanguageCode == languageCode);

            var isValid = translation != null && !string.IsNullOrWhiteSpace(translation.TranslatedValue);
            return ApiResponseDto<bool>.SuccessResponse(isValid, isValid ? "Translation is valid" : "Translation is missing or invalid");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating translation for flag value ID {FlagValueId} and language code {LanguageCode}", flagValueId, languageCode);
            return ApiResponseDto<bool>.ErrorResponse("Error validating translation", 500);
        }
    }
}
