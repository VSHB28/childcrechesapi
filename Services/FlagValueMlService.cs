using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using Microsoft.Extensions.Logging;

namespace ChildApp_BRD.Services;

public class FlagValueMlService : IFlagValueMlService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<FlagValueMlService> _logger;

    public FlagValueMlService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<FlagValueMlService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<FlagValueMlDto>> GetByIdAsync(int id)
    {
        try
        {
            var flagValueMl = await _unitOfWork.Repository<Flagvaluesml>()
                .GetByConditionAsync(fvm => fvm.Id == id);

            if (flagValueMl == null)
            {
                return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Flag value translation not found", 404);
            }

            var dto = _mapper.Map<FlagValueMlDto>(flagValueMl);
            return ApiResponseDto<FlagValueMlDto>.SuccessResponse(dto, "Flag value translation retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag value translation with ID {Id}", id);
            return ApiResponseDto<FlagValueMlDto>.ErrorResponse("An error occurred while retrieving the flag value translation");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetAllAsync()
    {
        try
        {
            var flagValueMls = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllAsync();

            var dtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(dtos, "Flag value translations retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all flag value translations");
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("An error occurred while retrieving flag value translations");
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>> GetAllPaginatedAsync(PaginationDto pagination)
    {
        try
        {
            var flagValueMls = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllAsync();

            var totalRecords = flagValueMls.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedItems = flagValueMls
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            var dtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(paginatedItems);

            var paginatedResponse = new PaginatedResponseDto<FlagValueMlDto>
            {
                Data = dtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.SuccessResponse(paginatedResponse, "Flag value translations retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated flag value translations");
            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.ErrorResponse("An error occurred while retrieving flag value translations");
        }
    }

    public async Task<ApiResponseDto<FlagValueMlDto>> CreateAsync(CreateFlagValueMlDto createDto)
    {
        try
        {
            // Validate flag value exists
            var flagValue = await _unitOfWork.Repository<Flagvalue>()
                .GetByConditionAsync(fv => fv.Id == createDto.FlagValueId);

            if (flagValue == null)
            {
                return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Flag value not found", 404);
            }

            // Check if translation already exists for this language
            var existingTranslation = await _unitOfWork.Repository<Flagvaluesml>()
                .GetByConditionAsync(fvm => fvm.Flagvalueid == createDto.FlagValueId && fvm.LanguageCode == createDto.LanguageCode);

            if (existingTranslation != null)
            {
                return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Translation already exists for this language", 409);
            }

            var flagValueMl = _mapper.Map<Flagvaluesml>(createDto);
            await _unitOfWork.Repository<Flagvaluesml>().AddAsync(flagValueMl);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<FlagValueMlDto>(flagValueMl);
            return ApiResponseDto<FlagValueMlDto>.SuccessResponse(resultDto, "Flag value translation created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating flag value translation");
            return ApiResponseDto<FlagValueMlDto>.ErrorResponse("An error occurred while creating the flag value translation");
        }
    }

    public async Task<ApiResponseDto<FlagValueMlDto>> UpdateAsync(int id, UpdateFlagValueMlDto updateDto)
    {
        try
        {
            var flagValueMl = await _unitOfWork.Repository<Flagvaluesml>()
                .GetByConditionAsync(fvm => fvm.Id == id);

            if (flagValueMl == null)
            {
                return ApiResponseDto<FlagValueMlDto>.ErrorResponse("Flag value translation not found", 404);
            }

            flagValueMl.Translatedvalue = updateDto.TranslatedValue;
            _unitOfWork.Repository<Flagvaluesml>().Update(flagValueMl);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<FlagValueMlDto>(flagValueMl);
            return ApiResponseDto<FlagValueMlDto>.SuccessResponse(resultDto, "Flag value translation updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating flag value translation with ID {Id}", id);
            return ApiResponseDto<FlagValueMlDto>.ErrorResponse("An error occurred while updating the flag value translation");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var flagValueMl = await _unitOfWork.Repository<Flagvaluesml>()
                .GetByConditionAsync(fvm => fvm.Id == id);

            if (flagValueMl == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Flag value translation not found", 404);
            }

            _unitOfWork.Repository<Flagvaluesml>().Delete(flagValueMl);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Flag value translation deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting flag value translation with ID {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the flag value translation");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetByFlagValueIdAsync(int flagValueId)
    {
        try
        {
            var flagValueMls = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => fvm.Flagvalueid == flagValueId);

            var dtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(dtos, "Flag value translations retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving translations for flag value ID {FlagValueId}", flagValueId);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("An error occurred while retrieving flag value translations");
        }
    }

    public async Task<ApiResponseDto<FlagValueMlGroupDto>> GetTranslationsGroupedAsync(int flagValueId)
    {
        try
        {
            var flagValue = await _unitOfWork.Repository<Flagvalue>()
                .GetByConditionAsync(fv => fv.Id == flagValueId);

            if (flagValue == null)
            {
                return ApiResponseDto<FlagValueMlGroupDto>.ErrorResponse("Flag value not found", 404);
            }

            var translations = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => fvm.Flagvalueid == flagValueId);

            var translationDtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(translations);

            var result = new FlagValueMlGroupDto
            {
                FlagValueId = flagValueId,
                OriginalValue = flagValue.Value,
                FlagCode = flagValue.Flagcode,
                ValueId = flagValue.Valueid,
                Translations = translationDtos.ToList()
            };

            return ApiResponseDto<FlagValueMlGroupDto>.SuccessResponse(result, "Grouped translations retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving grouped translations for flag value ID {FlagValueId}", flagValueId);
            return ApiResponseDto<FlagValueMlGroupDto>.ErrorResponse("An error occurred while retrieving grouped translations");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetByLanguageCodeAsync(int LanguageCode)
    {
        try
        {
            var flagValueMls = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => fvm.LanguageCode == LanguageCode);

            var dtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(dtos, "Language specific translations retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving translations for language code {LanguageCode}", LanguageCode);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("An error occurred while retrieving language specific translations");
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>> GetByLanguageCodePaginatedAsync(int LanguageCode, PaginationDto pagination)
    {
        try
        {
            var flagValueMls = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => fvm.LanguageCode == LanguageCode);

            var totalRecords = flagValueMls.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedItems = flagValueMls
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            var dtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(paginatedItems);

            var paginatedResponse = new PaginatedResponseDto<FlagValueMlDto>
            {
                Data = dtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.SuccessResponse(paginatedResponse, "Language specific translations retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated translations for language code {LanguageCode}", LanguageCode);
            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.ErrorResponse("An error occurred while retrieving language specific translations");
        }
    }

    public async Task<ApiResponseDto<LanguageSpecificFlagDto>> GetLanguageSpecificFlagsAsync(int LanguageCode)
    {
        try
        {
            var flagValueMls = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => fvm.LanguageCode == LanguageCode);

            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllAsync();

            var translationDtos = new List<FlagValueTranslationDto>();

            foreach (var ml in flagValueMls)
            {
                var flagValue = flagValues.FirstOrDefault(fv => fv.Id == ml.Flagvalueid);
                if (flagValue != null)
                {
                    translationDtos.Add(new FlagValueTranslationDto
                    {
                        Id = ml.Id,
                        FlagValueId = ml.Flagvalueid,
                        LanguageCode = ml.LanguageCode,
                        TranslatedValue = ml.Translatedvalue
                    });
                }
            }

            var result = new LanguageSpecificFlagDto
            {
                LanguageCode = LanguageCode,
                FlagTranslations = translationDtos.ToList()
            };

            return ApiResponseDto<LanguageSpecificFlagDto>.SuccessResponse(result, "Language specific flags retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving language specific flags for language code {LanguageCode}", LanguageCode);
            return ApiResponseDto<LanguageSpecificFlagDto>.ErrorResponse("An error occurred while retrieving language specific flags");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetByFlagCodeAndLanguageAsync(int flagCode, int LanguageCode)
    {
        try
        {
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Flagcode == flagCode);

            var flagValueIds = flagValues.Select(fv => fv.Id).ToList();

            var flagValueMls = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => flagValueIds.Contains(fvm.Flagvalueid) && fvm.LanguageCode == LanguageCode);

            var dtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(flagValueMls);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(dtos, "Flag code specific translations retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving translations for flag code {FlagCode} and language {LanguageCode}", flagCode, LanguageCode);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("An error occurred while retrieving flag code specific translations");
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>> GetByFlagCodeAndLanguagePaginatedAsync(int flagCode, int LanguageCode, PaginationDto pagination)
    {
        try
        {
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Flagcode == flagCode);

            var flagValueIds = flagValues.Select(fv => fv.Id).ToList();

            var flagValueMls = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => flagValueIds.Contains(fvm.Flagvalueid) && fvm.LanguageCode == LanguageCode);

            var totalRecords = flagValueMls.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedItems = flagValueMls
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            var dtos = _mapper.Map<IEnumerable<FlagValueMlDto>>(paginatedItems);

            var paginatedResponse = new PaginatedResponseDto<FlagValueMlDto>
            {
                Data = dtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.SuccessResponse(paginatedResponse, "Flag code specific translations retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated translations for flag code {FlagCode} and language {LanguageCode}", flagCode, LanguageCode);
            return ApiResponseDto<PaginatedResponseDto<FlagValueMlDto>>.ErrorResponse("An error occurred while retrieving flag code specific translations");
        }
    }

    public async Task<ApiResponseDto<bool>> CreateBulkTranslationsAsync(BulkTranslationDto bulkDto)
    {
        try
        {
            var translations = new List<Flagvaluesml>();

            foreach (var item in bulkDto.Translations)
            {
                // Check if flag value exists
                var flagValue = await _unitOfWork.Repository<Flagvalue>()
                    .GetByConditionAsync(fv => fv.Id == item.FlagValueId);

                if (flagValue == null)
                {
                    return ApiResponseDto<bool>.ErrorResponse($"Flag value with ID {item.FlagValueId} not found", 404);
                }

                // Check if translation already exists
                var existingTranslation = await _unitOfWork.Repository<Flagvaluesml>()
                    .GetByConditionAsync(fvm => fvm.Flagvalueid == item.FlagValueId && fvm.LanguageCode == bulkDto.LanguageCode);

                if (existingTranslation == null)
                {
                    translations.Add(new Flagvaluesml
                    {
                        Flagvalueid = item.FlagValueId,
                        LanguageCode = bulkDto.LanguageCode,
                        Translatedvalue = item.TranslatedValue
                    });
                }
            }

            if (translations.Any())
            {
                await _unitOfWork.Repository<Flagvaluesml>().AddRangeAsync(translations);
                await _unitOfWork.SaveChangesAsync();
            }

            return ApiResponseDto<bool>.SuccessResponse(true, $"Bulk translations created successfully. {translations.Count} translations added.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating bulk translations for language code {LanguageCode}", bulkDto.LanguageCode);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while creating bulk translations");
        }
    }

    public async Task<ApiResponseDto<bool>> UpdateBulkTranslationsAsync(BulkTranslationDto bulkDto)
    {
        try
        {
            int updatedCount = 0;

            foreach (var item in bulkDto.Translations)
            {
                var existingTranslation = await _unitOfWork.Repository<Flagvaluesml>()
                    .GetByConditionAsync(fvm => fvm.Flagvalueid == item.FlagValueId && fvm.LanguageCode == bulkDto.LanguageCode);

                if (existingTranslation != null)
                {
                    existingTranslation.Translatedvalue = item.TranslatedValue;
                    _unitOfWork.Repository<Flagvaluesml>().Update(existingTranslation);
                    updatedCount++;
                }
            }

            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, $"Bulk translations updated successfully. {updatedCount} translations updated.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating bulk translations for language code {LanguageCode}", bulkDto.LanguageCode);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while updating bulk translations");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteTranslationsByLanguageAsync(int LanguageCode)
    {
        try
        {
            var translations = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => fvm.LanguageCode == LanguageCode);

            if (translations.Any())
            {
                _unitOfWork.Repository<Flagvaluesml>().DeleteRange(translations);
                await _unitOfWork.SaveChangesAsync();
            }

            return ApiResponseDto<bool>.SuccessResponse(true, $"All translations for language code {LanguageCode} deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting translations for language code {LanguageCode}", LanguageCode);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting translations by language");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteTranslationsByFlagValueAsync(int flagValueId)
    {
        try
        {
            var translations = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => fvm.Flagvalueid == flagValueId);

            if (translations.Any())
            {
                _unitOfWork.Repository<Flagvaluesml>().DeleteRange(translations);
                await _unitOfWork.SaveChangesAsync();
            }

            return ApiResponseDto<bool>.SuccessResponse(true, $"All translations for flag value ID {flagValueId} deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting translations for flag value ID {FlagValueId}", flagValueId);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting translations by flag value");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<int>>> GetAvailableLanguagesAsync()
    {
        try
        {
            var flagValueMls = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllAsync();

            var languages = flagValueMls.Select(fvm => fvm.LanguageCode).Distinct().OrderBy(l => l);

            return ApiResponseDto<IEnumerable<int>>.SuccessResponse(languages, "Available languages retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving available languages");
            return ApiResponseDto<IEnumerable<int>>.ErrorResponse("An error occurred while retrieving available languages");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueMlDto>>> GetMissingTranslationsAsync(int LanguageCode)
    {
        try
        {
            var allFlagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Isdeleted != true);

            var existingTranslations = await _unitOfWork.Repository<Flagvaluesml>()
                .GetAllByConditionAsync(fvm => fvm.LanguageCode == LanguageCode);

            var existingFlagValueIds = existingTranslations.Select(et => et.Flagvalueid).ToHashSet();

            var missingTranslations = allFlagValues
                .Where(fv => !existingFlagValueIds.Contains(fv.Id))
                .Select(fv => new FlagValueMlDto
                {
                    FlagValueId = fv.Id,
                    LanguageCode = LanguageCode,
                    TranslatedValue = "", // Empty for missing translations
                    FlagValueOriginal = fv.Value,
                    FlagCode = fv.Flagcode,
                    ValueId = fv.Valueid
                });

            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.SuccessResponse(missingTranslations, "Missing translations retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving missing translations for language code {LanguageCode}", LanguageCode);
            return ApiResponseDto<IEnumerable<FlagValueMlDto>>.ErrorResponse("An error occurred while retrieving missing translations");
        }
    }

    public async Task<ApiResponseDto<bool>> ValidateTranslationAsync(int flagValueId, int LanguageCode)
    {
        try
        {
            var flagValue = await _unitOfWork.Repository<Flagvalue>()
                .GetByConditionAsync(fv => fv.Id == flagValueId);

            if (flagValue == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Flag value not found", 404);
            }

            var translation = await _unitOfWork.Repository<Flagvaluesml>()
                .GetByConditionAsync(fvm => fvm.Flagvalueid == flagValueId && fvm.LanguageCode == LanguageCode);

            var isValid = translation != null && !string.IsNullOrWhiteSpace(translation.Translatedvalue);

            return ApiResponseDto<bool>.SuccessResponse(isValid, 
                isValid ? "Translation is valid" : "Translation is missing or invalid");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating translation for flag value ID {FlagValueId} and language {LanguageCode}", flagValueId, LanguageCode);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while validating translation");
        }
    }
}
