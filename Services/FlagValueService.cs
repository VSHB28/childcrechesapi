using AutoMapper;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;
using ChildApp_BRD.Models;
using Microsoft.Extensions.Logging;

namespace ChildApp_BRD.Services;

public class FlagValueService : IFlagValueService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<FlagValueService> _logger;

    public FlagValueService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<FlagValueService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<FlagValueDto>> GetByIdAsync(int id)
    {
        try
        {
            var flagValue = await _unitOfWork.Repository<Flagvalue>()
                .GetByConditionAsync(fv => fv.Id == id);

            if (flagValue == null)
            {
                return ApiResponseDto<FlagValueDto>.ErrorResponse("Flag value not found", 404);
            }

            var flagValueDto = _mapper.Map<FlagValueDto>(flagValue);
            return ApiResponseDto<FlagValueDto>.SuccessResponse(flagValueDto, "Flag value retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag value with ID {Id}", id);
            return ApiResponseDto<FlagValueDto>.ErrorResponse("An error occurred while retrieving the flag value");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetAllAsync()
    {
        try
        {
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllAsync();

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos, "Flag values retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all flag values");
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("An error occurred while retrieving flag values");
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetAllPaginatedAsync(PaginationDto pagination)
    {
        try
        {
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllAsync();

            var totalRecords = flagValues.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedValues = flagValues
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(paginatedValues);

            var paginatedResponse = new PaginatedResponseDto<FlagValueDto>
            {
                Data = flagValueDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.SuccessResponse(paginatedResponse, "Flag values retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated flag values");
            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.ErrorResponse("An error occurred while retrieving flag values");
        }
    }

    public async Task<ApiResponseDto<FlagValueDto>> CreateAsync(CreateFlagValueDto createDto)
    {
        try
        {
            // Validate flag code exists
            var flag = await _unitOfWork.Repository<Mstflag>()
                .GetByConditionAsync(f => f.Flagcode == createDto.FlagCode);

            if (flag == null)
            {
                return ApiResponseDto<FlagValueDto>.ErrorResponse("Flag code not found", 404);
            }

            // Check if value ID already exists for this flag
            var existingValue = await _unitOfWork.Repository<Flagvalue>()
                .GetByConditionAsync(fv => fv.Valueid == createDto.ValueId && fv.Flagcode == createDto.FlagCode);

            if (existingValue != null)
            {
                return ApiResponseDto<FlagValueDto>.ErrorResponse("Value ID already exists for this flag", 409);
            }

            var flagValue = _mapper.Map<Flagvalue>(createDto);

            await _unitOfWork.Repository<Flagvalue>().AddAsync(flagValue);
            await _unitOfWork.SaveChangesAsync();

            // Add translations
            foreach (var translation in createDto.Translations)
            {
                var flagValueMl = new Flagvaluesml
                {
                    Flagvalueid = flagValue.Id,
                    LanguageCode = translation.LanguageCode,
                    Translatedvalue = translation.TranslatedValue
                };

                await _unitOfWork.Repository<Flagvaluesml>().AddAsync(flagValueMl);
            }

            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<FlagValueDto>(flagValue);
            return ApiResponseDto<FlagValueDto>.SuccessResponse(resultDto, "Flag value created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating flag value");
            return ApiResponseDto<FlagValueDto>.ErrorResponse("An error occurred while creating the flag value");
        }
    }

    public async Task<ApiResponseDto<FlagValueDto>> UpdateAsync(int id, UpdateFlagValueDto updateDto)
    {
        try
        {
            var flagValue = await _unitOfWork.Repository<Flagvalue>()
                .GetByConditionAsync(fv => fv.Id == id);

            if (flagValue == null)
            {
                return ApiResponseDto<FlagValueDto>.ErrorResponse("Flag value not found", 404);
            }

            // Update main properties
            if (!string.IsNullOrWhiteSpace(updateDto.Value))
            {
                flagValue.Value = updateDto.Value;
            }

            if (updateDto.Sequence.HasValue)
            {
                flagValue.Sequence = updateDto.Sequence.Value;
            }

            if (updateDto.IsDeleted.HasValue)
            {
                flagValue.Isdeleted = updateDto.IsDeleted.Value;
            }

            _unitOfWork.Repository<Flagvalue>().Update(flagValue);

            // Update translations if provided
            if (updateDto.Translations != null)
            {
                foreach (var translation in updateDto.Translations)
                {
                    if (translation.Id.HasValue)
                    {
                        // Update existing translation
                        var existingTranslation = await _unitOfWork.Repository<Flagvaluesml>()
                            .GetByConditionAsync(t => t.Id == translation.Id.Value);

                        if (existingTranslation != null)
                        {
                            existingTranslation.Translatedvalue = translation.TranslatedValue;
                            _unitOfWork.Repository<Flagvaluesml>().Update(existingTranslation);
                        }
                    }
                    else
                    {
                        // Add new translation
                        var newTranslation = new Flagvaluesml
                        {
                            Flagvalueid = id,
                            LanguageCode = translation.LanguageCode,
                            Translatedvalue = translation.TranslatedValue
                        };

                        await _unitOfWork.Repository<Flagvaluesml>().AddAsync(newTranslation);
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<FlagValueDto>(flagValue);
            return ApiResponseDto<FlagValueDto>.SuccessResponse(resultDto, "Flag value updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating flag value with ID {Id}", id);
            return ApiResponseDto<FlagValueDto>.ErrorResponse("An error occurred while updating the flag value");
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var flagValue = await _unitOfWork.Repository<Flagvalue>()
                .GetByConditionAsync(fv => fv.Id == id);

            if (flagValue == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Flag value not found", 404);
            }

            // Soft delete by setting IsDeleted = true
            flagValue.Isdeleted = true;
            _unitOfWork.Repository<Flagvalue>().Update(flagValue);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Flag value deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting flag value with ID {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while deleting the flag value");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetByFlagCodeAsync(int flagCode)
    {
        try
        {
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Flagcode == flagCode);

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues.OrderBy(fv => fv.Sequence));
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos, "Flag values retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("An error occurred while retrieving flag values");
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetByFlagCodePaginatedAsync(int flagCode, PaginationDto pagination)
    {
        try
        {
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Flagcode == flagCode);

            var orderedValues = flagValues.OrderBy(fv => fv.Sequence);
            var totalRecords = orderedValues.Count();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var paginatedValues = orderedValues
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize);

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(paginatedValues);

            var paginatedResponse = new PaginatedResponseDto<FlagValueDto>
            {
                Data = flagValueDtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.SuccessResponse(paginatedResponse, "Flag values retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated flag values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.ErrorResponse("An error occurred while retrieving flag values");
        }
    }

    public async Task<ApiResponseDto<FlagValueListDto>> GetFlagWithValuesAsync(int flagCode)
    {
        try
        {
            var flag = await _unitOfWork.Repository<Mstflag>()
                .GetByConditionAsync(f => f.Flagcode == flagCode);

            if (flag == null)
            {
                return ApiResponseDto<FlagValueListDto>.ErrorResponse("Flag not found", 404);
            }

            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Flagcode == flagCode && fv.Isdeleted != true);

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues.OrderBy(fv => fv.Sequence));

            var result = new FlagValueListDto
            {
                FlagCode = flag.Flagcode,
                FlagName = flag.Flagname,
                Values = flagValueDtos.ToList()
            };

            return ApiResponseDto<FlagValueListDto>.SuccessResponse(result, "Flag with values retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag with values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<FlagValueListDto>.ErrorResponse("An error occurred while retrieving flag with values");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueListDto>>> GetAllFlagsWithValuesAsync()
    {
        try
        {
            var flags = await _unitOfWork.Repository<Mstflag>().GetAllAsync();
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Isdeleted != true);

            var result = new List<FlagValueListDto>();

            foreach (var flag in flags)
            {
                var values = flagValues.Where(fv => fv.Flagcode == flag.Flagcode).OrderBy(fv => fv.Sequence);
                var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(values);

                result.Add(new FlagValueListDto
                {
                    FlagCode = flag.Flagcode,
                    FlagName = flag.Flagname,
                    Values = flagValueDtos.ToList()
                });
            }

            return ApiResponseDto<IEnumerable<FlagValueListDto>>.SuccessResponse(result, "All flags with values retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all flags with values");
            return ApiResponseDto<IEnumerable<FlagValueListDto>>.ErrorResponse("An error occurred while retrieving flags with values");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveValuesAsync()
    {
        try
        {
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Isdeleted != true);

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues.OrderBy(fv => fv.Flagcode).ThenBy(fv => fv.Sequence));
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos, "Active flag values retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active flag values");
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("An error occurred while retrieving active flag values");
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveValuesByFlagCodeAsync(int flagCode)
    {
        try
        {
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Flagcode == flagCode && fv.Isdeleted != true);

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues.OrderBy(fv => fv.Sequence));
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos, "Active flag values retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active flag values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("An error occurred while retrieving active flag values");
        }
    }

    public async Task<ApiResponseDto<bool>> UpdateSequenceAsync(int id, int sequence)
    {
        try
        {
            var flagValue = await _unitOfWork.Repository<Flagvalue>()
                .GetByConditionAsync(fv => fv.Id == id);

            if (flagValue == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Flag value not found", 404);
            }

            flagValue.Sequence = sequence;
            _unitOfWork.Repository<Flagvalue>().Update(flagValue);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Sequence updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating sequence for flag value ID {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while updating the sequence");
        }
    }

    public async Task<ApiResponseDto<bool>> ReorderValuesAsync(int flagCode, List<int> orderedIds)
    {
        try
        {
            var flagValues = await _unitOfWork.Repository<Flagvalue>()
                .GetAllByConditionAsync(fv => fv.Flagcode == flagCode);

            for (int i = 0; i < orderedIds.Count; i++)
            {
                var flagValue = flagValues.FirstOrDefault(fv => fv.Id == orderedIds[i]);
                if (flagValue != null)
                {
                    flagValue.Sequence = i + 1;
                    _unitOfWork.Repository<Flagvalue>().Update(flagValue);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Values reordered successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reordering values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<bool>.ErrorResponse("An error occurred while reordering values");
        }
    }
}
