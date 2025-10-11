using AutoMapper;
using ChildCreches.DTOs;
using ChildCreches.Interfaces;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace ChildCreches.Services;

/// <summary>
/// Base service class providing common CRUD operations using GenericRepository
/// </summary>
/// <typeparam name="TEntity">Entity type</typeparam>
/// <typeparam name="TDto">DTO type</typeparam>
/// <typeparam name="TCreateDto">Create DTO type</typeparam>
/// <typeparam name="TUpdateDto">Update DTO type</typeparam>
public abstract class BaseService<TEntity, TDto, TCreateDto, TUpdateDto>
    where TEntity : class
    where TDto : class
    where TCreateDto : class
    where TUpdateDto : class
{
    protected readonly IGenericRepository<TEntity> _repository;
    protected readonly IMapper _mapper;
    protected readonly ILogger _logger;

    public BaseService(IGenericRepository<TEntity> repository, IMapper mapper, ILogger logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get entity by ID with optional includes
    /// </summary>
    public virtual async Task<ApiResponseDto<TDto>> GetByIdAsync(int id, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object?>>? include = null)
    {
        try
        {
            TEntity? entity;
            if (include != null)
            {
                entity = await _repository.GetByIdWithIncludeAsync(id, include);
            }
            else
            {
                entity = await _repository.GetByIdAsync(id);
            }

            if (entity == null)
            {
                return ApiResponseDto<TDto>.ErrorResponse($"{typeof(TEntity).Name} not found", 404);
            }

            var dto = _mapper.Map<TDto>(entity);
            return ApiResponseDto<TDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error retrieving {typeof(TEntity).Name} with ID {{Id}}", id);
            return ApiResponseDto<TDto>.ErrorResponse($"Error retrieving {typeof(TEntity).Name}", 500);
        }
    }

    /// <summary>
    /// Get all entities with optional includes
    /// </summary>
    public virtual async Task<ApiResponseDto<IEnumerable<TDto>>> GetAllAsync(Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object?>>? include = null)
    {
        try
        {
            IEnumerable<TEntity> entities;
            if (include != null)
            {
                entities = await _repository.GetAllWithIncludeAsync(include);
            }
            else
            {
                entities = await _repository.GetAllAsync();
            }

            var dtos = _mapper.Map<IEnumerable<TDto>>(entities);
            return ApiResponseDto<IEnumerable<TDto>>.SuccessResponse(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error retrieving all {typeof(TEntity).Name}s");
            return ApiResponseDto<IEnumerable<TDto>>.ErrorResponse($"Error retrieving {typeof(TEntity).Name}s", 500);
        }
    }

    /// <summary>
    /// Get paginated entities with optional predicate and includes
    /// </summary>
    public virtual async Task<ApiResponseDto<PaginatedResponseDto<TDto>>> GetAllPaginatedAsync(
        PaginationDto pagination,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object?>>? include = null)
    {
        try
        {
            var totalRecords = await _repository.GetTotalCountAsync(predicate);
            var totalPages = (int)Math.Ceiling((double)totalRecords / pagination.PageSize);

            var entities = await _repository.GetPagedAsync(
                pagination.PageNumber,
                pagination.PageSize,
                predicate,
                include
            );

            var dtos = _mapper.Map<IEnumerable<TDto>>(entities);

            var paginatedResponse = new PaginatedResponseDto<TDto>
            {
                Data = dtos,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                HasNextPage = pagination.PageNumber < totalPages,
                HasPreviousPage = pagination.PageNumber > 1
            };

            return ApiResponseDto<PaginatedResponseDto<TDto>>.SuccessResponse(paginatedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error retrieving paginated {typeof(TEntity).Name}s");
            return ApiResponseDto<PaginatedResponseDto<TDto>>.ErrorResponse($"Error retrieving {typeof(TEntity).Name}s", 500);
        }
    }

    /// <summary>
    /// Create new entity
    /// </summary>
    public virtual async Task<ApiResponseDto<TDto>> CreateAsync(TCreateDto createDto)
    {
        try
        {
            var entity = _mapper.Map<TEntity>(createDto);
            await _repository.AddAsync(entity);
            // Note: SaveChangesAsync should be called by the calling service using UnitOfWork
            var dto = _mapper.Map<TDto>(entity);
            return ApiResponseDto<TDto>.SuccessResponse(dto, $"{typeof(TEntity).Name} created successfully", 201);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error creating {typeof(TEntity).Name}");
            return ApiResponseDto<TDto>.ErrorResponse($"Error creating {typeof(TEntity).Name}", 500);
        }
    }

    /// <summary>
    /// Update existing entity
    /// </summary>
    public virtual async Task<ApiResponseDto<TDto>> UpdateAsync(int id, TUpdateDto updateDto)
    {
        try
        {
            var existingEntity = await _repository.GetByIdAsync(id);
            if (existingEntity == null)
            {
                return ApiResponseDto<TDto>.ErrorResponse($"{typeof(TEntity).Name} not found", 404);
            }

            _mapper.Map(updateDto, existingEntity);
            _repository.Update(existingEntity);
            // Note: SaveChangesAsync should be called by the calling service using UnitOfWork
            var dto = _mapper.Map<TDto>(existingEntity);
            return ApiResponseDto<TDto>.SuccessResponse(dto, $"{typeof(TEntity).Name} updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating {typeof(TEntity).Name} with ID {{Id}}", id);
            return ApiResponseDto<TDto>.ErrorResponse($"Error updating {typeof(TEntity).Name}", 500);
        }
    }

    /// <summary>
    /// Delete entity
    /// </summary>
    public virtual async Task<ApiResponseDto<bool>> DeleteAsync(int id)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                return ApiResponseDto<bool>.ErrorResponse($"{typeof(TEntity).Name} not found", 404);
            }

            _repository.Delete(entity);
            // Note: SaveChangesAsync should be called by the calling service using UnitOfWork
            return ApiResponseDto<bool>.SuccessResponse(true, $"{typeof(TEntity).Name} deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error deleting {typeof(TEntity).Name} with ID {{Id}}", id);
            return ApiResponseDto<bool>.ErrorResponse($"Error deleting {typeof(TEntity).Name}", 500);
        }
    }

    /// <summary>
    /// Find entities by condition
    /// </summary>
    public virtual async Task<ApiResponseDto<IEnumerable<TDto>>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object?>>? include = null)
    {
        try
        {
            IEnumerable<TEntity> entities;
            if (include != null)
            {
                entities = await _repository.FindWithIncludeAsync(predicate, include);
            }
            else
            {
                entities = await _repository.FindAsync(predicate);
            }

            var dtos = _mapper.Map<IEnumerable<TDto>>(entities);
            return ApiResponseDto<IEnumerable<TDto>>.SuccessResponse(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error finding {typeof(TEntity).Name}s");
            return ApiResponseDto<IEnumerable<TDto>>.ErrorResponse($"Error finding {typeof(TEntity).Name}s", 500);
        }
    }

    /// <summary>
    /// Count entities with optional predicate
    /// </summary>
    public virtual async Task<ApiResponseDto<int>> CountAsync(Expression<Func<TEntity, bool>>? predicate = null)
    {
        try
        {
            var count = predicate != null 
                ? await _repository.CountAsync(predicate)
                : await _repository.CountAsync();
            
            return ApiResponseDto<int>.SuccessResponse(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error counting {typeof(TEntity).Name}s");
            return ApiResponseDto<int>.ErrorResponse($"Error counting {typeof(TEntity).Name}s", 500);
        }
    }

    /// <summary>
    /// Check if entity exists
    /// </summary>
    public virtual async Task<ApiResponseDto<bool>> ExistsAsync(Expression<Func<TEntity, bool>> predicate)
    {
        try
        {
            var exists = await _repository.ExistsAsync(predicate);
            return ApiResponseDto<bool>.SuccessResponse(exists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error checking existence of {typeof(TEntity).Name}");
            return ApiResponseDto<bool>.ErrorResponse($"Error checking existence of {typeof(TEntity).Name}", 500);
        }
    }
}
