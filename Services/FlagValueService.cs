using AutoMapper;
using ChildCreches.Data;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using ChildCreches.Models;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Services;

public class FlagValueService : IFlagValueService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<FlagValueService> _logger;

    public FlagValueService(ApplicationDbContext context, IMapper mapper, ILogger<FlagValueService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetAllAsync()
    {
        try
        {
            var flagValues = await _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .Include(fv => fv.FlagCodeNavigation)
                .Where(fv => !fv.IsDeleted)
                .OrderBy(fv => fv.FlagCode)
                .ThenBy(fv => fv.Sequence)
                .ToListAsync();

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all flag values");
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("Error retrieving flag values", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetAllPaginatedAsync(PaginationDto pagination)
    {
        try
        {
            var query = _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .Include(fv => fv.FlagCodeNavigation)
                .Where(fv => !fv.IsDeleted)
                .OrderBy(fv => fv.FlagCode)
                .ThenBy(fv => fv.Sequence);

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var flagValues = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues);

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

            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.SuccessResponse(paginatedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated flag values");
            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.ErrorResponse("Error retrieving flag values", 500);
        }
    }

    public async Task<ApiResponseDto<FlagValueDto>> GetByIdAsync(int id)
    {
        try
        {
            var flagValue = await _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .Include(fv => fv.FlagCodeNavigation)
                .FirstOrDefaultAsync(fv => fv.Id == id && !fv.IsDeleted);

            if (flagValue == null)
            {
                return ApiResponseDto<FlagValueDto>.ErrorResponse("Flag value not found", 404);
            }

            var flagValueDto = _mapper.Map<FlagValueDto>(flagValue);
            return ApiResponseDto<FlagValueDto>.SuccessResponse(flagValueDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag value with ID {Id}", id);
            return ApiResponseDto<FlagValueDto>.ErrorResponse("Error retrieving flag value", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetByFlagCodeAsync(int flagCode)
    {
        try
        {
            var flagValues = await _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .Include(fv => fv.FlagCodeNavigation)
                .Where(fv => fv.FlagCode == flagCode && !fv.IsDeleted)
                .OrderBy(fv => fv.Sequence)
                .ThenBy(fv => fv.ValueId)
                .ToListAsync();

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("Error retrieving flag values", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetByFlagCodePaginatedAsync(int flagCode, PaginationDto pagination)
    {
        try
        {
            var query = _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .Include(fv => fv.FlagCodeNavigation)
                .Where(fv => fv.FlagCode == flagCode && !fv.IsDeleted)
                .OrderBy(fv => fv.Sequence)
                .ThenBy(fv => fv.ValueId);

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var flagValues = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues);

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

            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.SuccessResponse(paginatedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated flag values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.ErrorResponse("Error retrieving flag values", 500);
        }
    }

    public async Task<ApiResponseDto<FlagValueListDto>> GetFlagWithValuesAsync(int flagCode)
    {
        try
        {
            var flag = await _context.Mstflags
                .Include(f => f.FlagValues.Where(fv => !fv.IsDeleted))
                .ThenInclude(fv => fv.FlagValueMls)
                .FirstOrDefaultAsync(f => f.Id == flagCode);

            if (flag == null)
            {
                return ApiResponseDto<FlagValueListDto>.ErrorResponse("Flag not found", 404);
            }

            var flagValueListDto = _mapper.Map<FlagValueListDto>(flag);
            return ApiResponseDto<FlagValueListDto>.SuccessResponse(flagValueListDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag with values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<FlagValueListDto>.ErrorResponse("Error retrieving flag with values", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueListDto>>> GetAllFlagsWithValuesAsync()
    {
        try
        {
            var flags = await _context.Mstflags
                .Include(f => f.FlagValues.Where(fv => !fv.IsDeleted))
                .ThenInclude(fv => fv.FlagValueMls)
                .Where(f => f.IsActive)
                .OrderBy(f => f.Id)
                .ToListAsync();

            var flagValueListDtos = _mapper.Map<IEnumerable<FlagValueListDto>>(flags);
            return ApiResponseDto<IEnumerable<FlagValueListDto>>.SuccessResponse(flagValueListDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all flags with values");
            return ApiResponseDto<IEnumerable<FlagValueListDto>>.ErrorResponse("Error retrieving flags with values", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveValuesAsync()
    {
        try
        {
            var flagValues = await _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .Include(fv => fv.FlagCodeNavigation)
                .Where(fv => !fv.IsDeleted)
                .OrderBy(fv => fv.FlagCode)
                .ThenBy(fv => fv.Sequence)
                .ToListAsync();

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active flag values");
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("Error retrieving active flag values", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveValuesByFlagCodeAsync(int flagCode)
    {
        try
        {
            var flagValues = await _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .Include(fv => fv.FlagCodeNavigation)
                .Where(fv => fv.FlagCode == flagCode && !fv.IsDeleted)
                .OrderBy(fv => fv.Sequence)
                .ThenBy(fv => fv.ValueId)
                .ToListAsync();

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active flag values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("Error retrieving active flag values", 500);
        }
    }

    public async Task<ApiResponseDto<FlagValueDto>> CreateAsync(CreateFlagValueDto createDto)
    {
        try
        {
            var flagValue = _mapper.Map<FlagValue>(createDto);
            flagValue.CreatedAt = DateTime.UtcNow;
            flagValue.IsDeleted = false;

            _context.FlagValues.Add(flagValue);
            await _context.SaveChangesAsync();

            // Create translations if provided
            if (createDto.Translations?.Any() == true)
            {
                foreach (var translationDto in createDto.Translations)
                {
                    var translation = new FlagValueMl
                    {
                        FlagValueId = flagValue.Id,
                        LanguageCode = translationDto.LanguageCode,
                        TranslatedValue = translationDto.TranslatedValue,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.FlagValueMls.Add(translation);
                }
                await _context.SaveChangesAsync();
            }

            // Reload with translations
            var createdFlagValue = await _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .Include(fv => fv.FlagCodeNavigation)
                .FirstOrDefaultAsync(fv => fv.Id == flagValue.Id);

            var flagValueDto = _mapper.Map<FlagValueDto>(createdFlagValue);
            return ApiResponseDto<FlagValueDto>.SuccessResponse(flagValueDto, "Flag value created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating flag value");
            return ApiResponseDto<FlagValueDto>.ErrorResponse("Error creating flag value", 500);
        }
    }

    public async Task<ApiResponseDto<FlagValueDto>> UpdateAsync(int id, UpdateFlagValueDto updateDto)
    {
        try
        {
            var flagValue = await _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .FirstOrDefaultAsync(fv => fv.Id == id && !fv.IsDeleted);

            if (flagValue == null)
            {
                return ApiResponseDto<FlagValueDto>.ErrorResponse("Flag value not found", 404);
            }

            // Update basic properties
            if (!string.IsNullOrEmpty(updateDto.Value))
                flagValue.Value = updateDto.Value;
            
            if (updateDto.Sequence.HasValue)
                flagValue.Sequence = updateDto.Sequence.Value;
            
            if (updateDto.IsDeleted.HasValue)
                flagValue.IsDeleted = updateDto.IsDeleted.Value;

            flagValue.UpdatedAt = DateTime.UtcNow;

            // Update translations if provided
            if (updateDto.Translations?.Any() == true)
            {
                foreach (var translationDto in updateDto.Translations)
                {
                    if (translationDto.Id.HasValue)
                    {
                        // Update existing translation
                        var existingTranslation = flagValue.FlagValueMls
                            .FirstOrDefault(t => t.Id == translationDto.Id.Value);
                        
                        if (existingTranslation != null)
                        {
                            existingTranslation.TranslatedValue = translationDto.TranslatedValue;
                            existingTranslation.UpdatedAt = DateTime.UtcNow;
                        }
                    }
                    else
                    {
                        // Create new translation
                        var newTranslation = new FlagValueMl
                        {
                            FlagValueId = flagValue.Id,
                            LanguageCode = translationDto.LanguageCode,
                            TranslatedValue = translationDto.TranslatedValue,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.FlagValueMls.Add(newTranslation);
                    }
                }
            }

            await _context.SaveChangesAsync();

            // Reload with translations
            var updatedFlagValue = await _context.FlagValues
                .Include(fv => fv.FlagValueMls)
                .Include(fv => fv.FlagCodeNavigation)
                .FirstOrDefaultAsync(fv => fv.Id == id);

            var flagValueDto = _mapper.Map<FlagValueDto>(updatedFlagValue);
            return ApiResponseDto<FlagValueDto>.SuccessResponse(flagValueDto, "Flag value updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating flag value with ID {Id}", id);
            return ApiResponseDto<FlagValueDto>.ErrorResponse("Error updating flag value", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> UpdateSequenceAsync(int id, int sequence)
    {
        try
        {
            var flagValue = await _context.FlagValues
                .FirstOrDefaultAsync(fv => fv.Id == id && !fv.IsDeleted);

            if (flagValue == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Flag value not found", 404);
            }

            flagValue.Sequence = sequence;
            flagValue.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponseDto<bool>.SuccessResponse(true, "Sequence updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating sequence for flag value with ID {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Error updating sequence", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> ReorderValuesAsync(int flagCode, List<int> orderedIds)
    {
        try
        {
            var flagValues = await _context.FlagValues
                .Where(fv => fv.FlagCode == flagCode && !fv.IsDeleted)
                .ToListAsync();

            for (int i = 0; i < orderedIds.Count; i++)
            {
                var flagValue = flagValues.FirstOrDefault(fv => fv.Id == orderedIds[i]);
                if (flagValue != null)
                {
                    flagValue.Sequence = i + 1;
                    flagValue.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();
            return ApiResponseDto<bool>.SuccessResponse(true, "Values reordered successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reordering values for flag code {FlagCode}", flagCode);
            return ApiResponseDto<bool>.ErrorResponse("Error reordering values", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var flagValue = await _context.FlagValues
                .FirstOrDefaultAsync(fv => fv.Id == id && !fv.IsDeleted);

            if (flagValue == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Flag value not found", 404);
            }

            flagValue.IsDeleted = true;
            flagValue.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponseDto<bool>.SuccessResponse(true, "Flag value deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting flag value with ID {Id}", id);
            return ApiResponseDto<bool>.ErrorResponse("Error deleting flag value", 500);
        }
    }
}
