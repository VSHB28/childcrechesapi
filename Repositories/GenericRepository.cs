using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using ChildCreches.Data;
using ChildCreches.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace ChildCreches.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
    }

    public virtual async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.SingleOrDefaultAsync(predicate);
    }

    public virtual async Task<T?> GetByConditionAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null)
    {
        IQueryable<T> query = _dbSet;

        if (include != null)
        {
            query = include(query);
        }

        return await query.FirstOrDefaultAsync(predicate);
    }

    public virtual async Task<T?> GetByConditionNoTrackingAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null)
    {
        IQueryable<T> query = _dbSet.AsNoTracking();

        if (include != null)
        {
            query = include(query);
        }

        return await query.FirstOrDefaultAsync(predicate);
    }

    public virtual async Task<IEnumerable<T>> GetAllByConditionAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
    }

    public virtual async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public virtual async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _dbSet.AddRangeAsync(entities);
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual void DeleteRange(IEnumerable<T> entities)
    {
        _dbSet.RemoveRange(entities);
    }

    public virtual async Task<int> CountAsync()
    {
        return await _dbSet.CountAsync();
    }

    public virtual async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.CountAsync(predicate);
    }

    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.AnyAsync(predicate);
    }

    // Additional methods for enhanced functionality
    public virtual async Task<IEnumerable<T>> GetAllWithIncludeAsync(Func<IQueryable<T>, IIncludableQueryable<T, object?>> include)
    {
        return await include(_dbSet.AsNoTracking()).ToListAsync();
    }

    public virtual async Task<IEnumerable<T>> FindWithIncludeAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IIncludableQueryable<T, object?>> include)
    {
        return await include(_dbSet.AsNoTracking()).Where(predicate).ToListAsync();
    }

    public virtual async Task<T?> GetByIdWithIncludeAsync(int id, Func<IQueryable<T>, IIncludableQueryable<T, object?>> include)
    {
        return await include(_dbSet.AsNoTracking()).FirstOrDefaultAsync(GetIdPredicate(id));
    }

    public virtual async Task<IEnumerable<T>> GetPagedAsync(int pageNumber, int pageSize, Expression<Func<T, bool>>? predicate = null, Func<IQueryable<T>, IIncludableQueryable<T, object?>>? include = null)
    {
        IQueryable<T> query = _dbSet.AsNoTracking();

        if (include != null)
        {
            query = include(query);
        }

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public virtual async Task<int> GetTotalCountAsync(Expression<Func<T, bool>>? predicate = null)
    {
        if (predicate != null)
        {
            return await _dbSet.CountAsync(predicate);
        }
        return await _dbSet.CountAsync();
    }

    public virtual async Task<IEnumerable<T>> GetOrderedAsync<TKey>(Expression<Func<T, TKey>> orderBy, bool ascending = true, Expression<Func<T, bool>>? predicate = null, Func<IQueryable<T>, IIncludableQueryable<T, object?>>? include = null)
    {
        IQueryable<T> query = _dbSet;

        if (include != null)
        {
            query = include(query);
        }

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        query = ascending ? query.OrderBy(orderBy) : query.OrderByDescending(orderBy);

        return await query.ToListAsync();
    }

    // Helper method to create ID predicate (dynamically finds the primary key property)
    private Expression<Func<T, bool>> GetIdPredicate(int id)
    {
        var parameter = Expression.Parameter(typeof(T), "x");

        // Try to find the primary key property dynamically
        var primaryKeyProperty = GetPrimaryKeyProperty();
        var property = Expression.Property(parameter, primaryKeyProperty);
        var constant = Expression.Constant(id);
        var equal = Expression.Equal(property, constant);
        return Expression.Lambda<Func<T, bool>>(equal, parameter);
    }

    // Helper method to get the primary key property name dynamically
    private string GetPrimaryKeyProperty()
    {
        // 1️⃣ Try via EF Metadata (most reliable)
        var entityType = _context.Model.FindEntityType(typeof(T));
        if (entityType?.FindPrimaryKey() != null)
        {
            var primaryKeyProperty = entityType.FindPrimaryKey()!.Properties.First();
            return primaryKeyProperty.Name;
        }

        // 2️⃣ Try [Key] attribute
        var keyAttr = typeof(T).GetProperties()
            .FirstOrDefault(p => Attribute.IsDefined(p, typeof(KeyAttribute)));
        if (keyAttr != null)
            return keyAttr.Name;

        // 3️⃣ Try naming conventions (Id, EntityId, etc.)
        var nameBased = typeof(T).GetProperties()
            .FirstOrDefault(p => p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase));
        if (nameBased != null)
            return nameBased.Name;

        // 4️⃣ Final fallback
        return "Id";
    }
}