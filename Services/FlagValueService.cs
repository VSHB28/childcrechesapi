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
                .Include(fv => fv.Flag)
                .Where(fv => !fv.IsDeleted)
                .OrderBy(fv => fv.FlagId)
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
                .Include(fv => fv.Flag)
                .Where(fv => !fv.IsDeleted)
                .OrderBy(fv => fv.FlagId)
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
                .Include(fv => fv.Flag)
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

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetByFlagIdAsync(int flagId)
    {
        try
        {
            var flagValues = await _context.FlagValues
                .Include(fv => fv.Flag)
                .Where(fv => fv.FlagId == flagId && !fv.IsDeleted)
                .OrderBy(fv => fv.Sequence)
                .ThenBy(fv => fv.ValueId)
                .ToListAsync();

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag values for Flag ID {FlagId}", flagId);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.ErrorResponse("Error retrieving flag values", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<FlagValueDto>>> GetByFlagIdPaginatedAsync(int flagId, PaginationDto pagination)
    {
        try
        {
            var query = _context.FlagValues
                .Include(fv => fv.Flag)
                .Where(fv => fv.FlagId == flagId && !fv.IsDeleted)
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
            _logger.LogError(ex, "Error retrieving paginated flag values for Flag ID {FlagId}", flagId);
            return ApiResponseDto<PaginatedResponseDto<FlagValueDto>>.ErrorResponse("Error retrieving flag values", 500);
        }
    }

    public async Task<ApiResponseDto<FlagValueListDto>> GetFlagWithValuesAsync(int flagId)
    {
        try
        {
            var flag = await _context.Mstflags
                .Include(f => f.FlagValues.Where(fv => !fv.IsDeleted))
                .FirstOrDefaultAsync(f => f.Id == flagId);

            if (flag == null)
            {
                return ApiResponseDto<FlagValueListDto>.ErrorResponse("Flag not found", 404);
            }

            var flagValueListDto = _mapper.Map<FlagValueListDto>(flag);
            return ApiResponseDto<FlagValueListDto>.SuccessResponse(flagValueListDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving flag with values for Flag ID {FlagId}", flagId);
            return ApiResponseDto<FlagValueListDto>.ErrorResponse("Error retrieving flag with values", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<FlagValueListDto>>> GetAllFlagsWithValuesAsync()
    {
        try
        {
            var flags = await _context.Mstflags
                .Include(f => f.FlagValues.Where(fv => !fv.IsDeleted))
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
                .Include(fv => fv.Flag)
                .Where(fv => !fv.IsDeleted)
                .OrderBy(fv => fv.FlagId)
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

    public async Task<ApiResponseDto<IEnumerable<FlagValueDto>>> GetActiveValuesByFlagIdAsync(int flagId)
    {
        try
        {
            var flagValues = await _context.FlagValues
                .Include(fv => fv.Flag)
                .Where(fv => fv.FlagId == flagId && !fv.IsDeleted)
                .OrderBy(fv => fv.Sequence)
                .ThenBy(fv => fv.ValueId)
                .ToListAsync();

            var flagValueDtos = _mapper.Map<IEnumerable<FlagValueDto>>(flagValues);
            return ApiResponseDto<IEnumerable<FlagValueDto>>.SuccessResponse(flagValueDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active flag values for Flag ID {FlagId}", flagId);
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

            // FlagValueMl functionality removed - using Languageid in FlagValue instead

            // Reload with related data
            var createdFlagValue = await _context.FlagValues
                .Include(fv => fv.Flag)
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
                .Include(fv => fv.Flag)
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

            // FlagValueMl functionality removed - using Languageid in FlagValue instead

            await _context.SaveChangesAsync();

            // Reload with related data
            var updatedFlagValue = await _context.FlagValues
                .Include(fv => fv.Flag)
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

    public async Task<ApiResponseDto<bool>> ReorderValuesAsync(int flagId, List<int> orderedIds)
    {
        try
        {
            var flagValues = await _context.FlagValues
                .Where(fv => fv.FlagId == flagId && !fv.IsDeleted)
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
            _logger.LogError(ex, "Error reordering values for Flag ID {FlagId}", flagId);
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

    // Combined API methods
    public async Task<ApiResponseDto<IEnumerable<CombinedFlagDto>>> GetAllCombinedFlagsAsync()
    {
        try
        {
            var flags = await _context.Mstflags
                .Include(f => f.FlagValues.Where(fv => !fv.IsDeleted))
                .Where(f => f.IsActive)
                .OrderBy(f => f.Id)
                .ToListAsync();

            var combinedFlags = flags.Select(flag => new CombinedFlagDto
            {
                FlagId = flag.Id,
                FlagName = flag.FlagName,
                Description = flag.Description,
                IsActive = flag.IsActive,
                CreatedAt = flag.CreatedAt,
                UpdatedAt = flag.UpdatedAt,
                CreatedBy = flag.CreatedBy,
                UpdatedBy = flag.UpdatedBy,
                FlagValues = flag.FlagValues.Select(fv => new FlagValueDto
                {
                    Id = fv.Id,
                    ValueId = fv.ValueId,
                    Value = fv.Value,
                    FlagId = fv.FlagId,
                    FlagName = flag.FlagName,
                    IsDeleted = fv.IsDeleted,
                    Sequence = fv.Sequence,
                    Icon = fv.Icon,
                    Languageid = fv.Languageid,
                    CreatedAt = fv.CreatedAt,
                    UpdatedAt = fv.UpdatedAt,
                    CreatedBy = fv.CreatedBy,
                    UpdatedBy = fv.UpdatedBy
                }).ToList()
            }).ToList();

            return ApiResponseDto<IEnumerable<CombinedFlagDto>>.SuccessResponse(combinedFlags);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all combined flags");
            return ApiResponseDto<IEnumerable<CombinedFlagDto>>.ErrorResponse("Error retrieving flags", 500);
        }
    }

    public async Task<ApiResponseDto<PaginatedResponseDto<CombinedFlagDto>>> GetAllCombinedFlagsPaginatedAsync(PaginationDto pagination)
    {
        try
        {
            var query = _context.Mstflags
                .Include(f => f.FlagValues.Where(fv => !fv.IsDeleted))
                .Where(f => f.IsActive)
                .OrderBy(f => f.Id);

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var flags = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            var combinedFlags = flags.Select(flag => new CombinedFlagDto
            {
                FlagId = flag.Id,
                FlagName = flag.FlagName,
                Description = flag.Description,
                IsActive = flag.IsActive,
                CreatedAt = flag.CreatedAt,
                UpdatedAt = flag.UpdatedAt,
                CreatedBy = flag.CreatedBy,
                UpdatedBy = flag.UpdatedBy,
                FlagValues = flag.FlagValues.Select(fv => new FlagValueDto
                {
                    Id = fv.Id,
                    ValueId = fv.ValueId,
                    Value = fv.Value,
                    FlagId = fv.FlagId,
                    FlagName = flag.FlagName,
                    IsDeleted = fv.IsDeleted,
                    Sequence = fv.Sequence,
                    Icon = fv.Icon,
                    Languageid = fv.Languageid,
                    CreatedAt = fv.CreatedAt,
                    UpdatedAt = fv.UpdatedAt,
                    CreatedBy = fv.CreatedBy,
                    UpdatedBy = fv.UpdatedBy
                }).ToList()
            }).ToList();

            var paginatedResponse = new PaginatedResponseDto<CombinedFlagDto>
            {
                Data = combinedFlags,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<CombinedFlagDto>>.SuccessResponse(paginatedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated combined flags");
            return ApiResponseDto<PaginatedResponseDto<CombinedFlagDto>>.ErrorResponse("Error retrieving flags", 500);
        }
    }

    public async Task<ApiResponseDto<CombinedFlagDto>> GetCombinedFlagByIdAsync(int flagId)
    {
        try
        {
            var flag = await _context.Mstflags
                .Include(f => f.FlagValues.Where(fv => !fv.IsDeleted))
                .FirstOrDefaultAsync(f => f.Id == flagId);

            if (flag == null)
            {
                return ApiResponseDto<CombinedFlagDto>.ErrorResponse("Flag not found", 404);
            }

            var combinedFlag = new CombinedFlagDto
            {
                FlagId = flag.Id,
                FlagName = flag.FlagName,
                Description = flag.Description,
                IsActive = flag.IsActive,
                CreatedAt = flag.CreatedAt,
                UpdatedAt = flag.UpdatedAt,
                CreatedBy = flag.CreatedBy,
                UpdatedBy = flag.UpdatedBy,
                FlagValues = flag.FlagValues.Select(fv => new FlagValueDto
                {
                    Id = fv.Id,
                    ValueId = fv.ValueId,
                    Value = fv.Value,
                    FlagId = fv.FlagId,
                    FlagName = flag.FlagName,
                    IsDeleted = fv.IsDeleted,
                    Sequence = fv.Sequence,
                    Icon = fv.Icon,
                    Languageid = fv.Languageid,
                    CreatedAt = fv.CreatedAt,
                    UpdatedAt = fv.UpdatedAt,
                    CreatedBy = fv.CreatedBy,
                    UpdatedBy = fv.UpdatedBy
                }).ToList()
            };

            return ApiResponseDto<CombinedFlagDto>.SuccessResponse(combinedFlag);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving combined flag with ID {FlagId}", flagId);
            return ApiResponseDto<CombinedFlagDto>.ErrorResponse("Error retrieving flag", 500);
        }
    }

    public async Task<ApiResponseDto<CombinedFlagDto>> CreateCombinedFlagAsync(CreateCombinedFlagDto createDto)
    {
        try
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            // Create the flag
            var flag = new Mstflag
            {
                FlagName = createDto.FlagName,
                Description = createDto.Description,
                IsActive = createDto.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "system" // TODO: Get from current user context
            };

            _context.Mstflags.Add(flag);
            await _context.SaveChangesAsync();

            // Create the flag values
            var flagValues = new List<FlagValue>();
            foreach (var valueDto in createDto.FlagValues)
            {
                var flagValue = new FlagValue
                {
                    ValueId = valueDto.ValueId,
                    Value = valueDto.Value,
                    FlagId = flag.Id,
                    Sequence = valueDto.Sequence,
                    Icon = valueDto.Icon,
                    Languageid = valueDto.Languageid,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "system" // TODO: Get from current user context
                };
                flagValues.Add(flagValue);
            }

            _context.FlagValues.AddRange(flagValues);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // Return the created combined flag
            var result = new CombinedFlagDto
            {
                FlagId = flag.Id,
                FlagName = flag.FlagName,
                Description = flag.Description,
                IsActive = flag.IsActive,
                CreatedAt = flag.CreatedAt,
                UpdatedAt = flag.UpdatedAt,
                CreatedBy = flag.CreatedBy,
                UpdatedBy = flag.UpdatedBy,
                FlagValues = flagValues.Select(fv => new FlagValueDto
                {
                    Id = fv.Id,
                    ValueId = fv.ValueId,
                    Value = fv.Value,
                    FlagId = fv.FlagId,
                    FlagName = flag.FlagName,
                    IsDeleted = fv.IsDeleted,
                    Sequence = fv.Sequence,
                    Icon = fv.Icon,
                    Languageid = fv.Languageid,
                    CreatedAt = fv.CreatedAt,
                    UpdatedAt = fv.UpdatedAt,
                    CreatedBy = fv.CreatedBy,
                    UpdatedBy = fv.UpdatedBy
                }).ToList()
            };

            return ApiResponseDto<CombinedFlagDto>.SuccessResponse(result, "Flag created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating combined flag");
            return ApiResponseDto<CombinedFlagDto>.ErrorResponse("Error creating flag", 500);
        }
    }

    public async Task<ApiResponseDto<CombinedFlagDto>> UpdateCombinedFlagAsync(int flagId, UpdateCombinedFlagDto updateDto)
    {
        try
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var flag = await _context.Mstflags
                .Include(f => f.FlagValues)
                .FirstOrDefaultAsync(f => f.Id == flagId);

            if (flag == null)
            {
                return ApiResponseDto<CombinedFlagDto>.ErrorResponse("Flag not found", 404);
            }

            // Update flag properties
            if (!string.IsNullOrEmpty(updateDto.FlagName))
                flag.FlagName = updateDto.FlagName;
            if (!string.IsNullOrEmpty(updateDto.Description))
                flag.Description = updateDto.Description;
            if (updateDto.IsActive.HasValue)
                flag.IsActive = updateDto.IsActive.Value;
            flag.UpdatedAt = DateTime.UtcNow;
            flag.UpdatedBy = "system"; // TODO: Get from current user context

            // Update flag values if provided
            if (updateDto.FlagValues != null && updateDto.FlagValues.Any())
            {
                // Soft delete existing values
                foreach (var existingValue in flag.FlagValues)
                {
                    existingValue.IsDeleted = true;
                    existingValue.UpdatedAt = DateTime.UtcNow;
                    existingValue.UpdatedBy = "system";
                }

                // Add new values
                var newFlagValues = new List<FlagValue>();
                foreach (var valueDto in updateDto.FlagValues)
                {
                    var flagValue = new FlagValue
                    {
                        ValueId = flag.FlagValues.Count + newFlagValues.Count + 1,
                        Value = valueDto.Value,
                        FlagId = flag.Id,
                        Sequence = valueDto.Sequence,
                        Icon = valueDto.Icon,
                        Languageid = valueDto.Languageid,
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "system"
                    };
                    newFlagValues.Add(flagValue);
                }

                _context.FlagValues.AddRange(newFlagValues);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // Return updated combined flag
            var updatedFlag = await GetCombinedFlagByIdAsync(flagId);
            return updatedFlag;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating combined flag with ID {FlagId}", flagId);
            return ApiResponseDto<CombinedFlagDto>.ErrorResponse("Error updating flag", 500);
        }
    }

    public async Task<ApiResponseDto<bool>> DeleteCombinedFlagAsync(int flagId)
    {
        try
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var flag = await _context.Mstflags
                .Include(f => f.FlagValues)
                .FirstOrDefaultAsync(f => f.Id == flagId);

            if (flag == null)
            {
                return ApiResponseDto<bool>.ErrorResponse("Flag not found", 404);
            }

            // Soft delete all flag values
            foreach (var flagValue in flag.FlagValues)
            {
                flagValue.IsDeleted = true;
                flagValue.UpdatedAt = DateTime.UtcNow;
                flagValue.UpdatedBy = "system";
            }

            // Soft delete the flag
            flag.IsActive = false;
            flag.UpdatedAt = DateTime.UtcNow;
            flag.UpdatedBy = "system";

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return ApiResponseDto<bool>.SuccessResponse(true, "Flag deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting combined flag with ID {FlagId}", flagId);
            return ApiResponseDto<bool>.ErrorResponse("Error deleting flag", 500);
        }
    }

    public async Task<ApiResponseDto<IEnumerable<CombinedFlagDto>>> GetActiveCombinedFlagsAsync()
    {
        try
        {
            var flags = await _context.Mstflags
                .Include(f => f.FlagValues.Where(fv => !fv.IsDeleted))
                .Where(f => f.IsActive)
                .OrderBy(f => f.Id)
                .ToListAsync();

            var combinedFlags = flags.Select(flag => new CombinedFlagDto
            {
                FlagId = flag.Id,
                FlagName = flag.FlagName,
                Description = flag.Description,
                IsActive = flag.IsActive,
                CreatedAt = flag.CreatedAt,
                UpdatedAt = flag.UpdatedAt,
                CreatedBy = flag.CreatedBy,
                UpdatedBy = flag.UpdatedBy,
                FlagValues = flag.FlagValues.Select(fv => new FlagValueDto
                {
                    Id = fv.Id,
                    ValueId = fv.ValueId,
                    Value = fv.Value,
                    FlagId = fv.FlagId,
                    FlagName = flag.FlagName,
                    IsDeleted = fv.IsDeleted,
                    Sequence = fv.Sequence,
                    Icon = fv.Icon,
                    Languageid = fv.Languageid,
                    CreatedAt = fv.CreatedAt,
                    UpdatedAt = fv.UpdatedAt,
                    CreatedBy = fv.CreatedBy,
                    UpdatedBy = fv.UpdatedBy
                }).ToList()
            }).ToList();

            return ApiResponseDto<IEnumerable<CombinedFlagDto>>.SuccessResponse(combinedFlags);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active combined flags");
            return ApiResponseDto<IEnumerable<CombinedFlagDto>>.ErrorResponse("Error retrieving active flags", 500);
        }
    }
}
