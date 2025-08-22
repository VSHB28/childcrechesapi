using ChildApp_BRD.Interfaces;
using System.Linq.Expressions;

namespace ChildApp_BRD.Services
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        protected readonly IGenericRepository<T> _repository;

        public GenericService(IGenericRepository<T> repository)
        {
            _repository = repository;
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> expression)
        {
            return await _repository.FindAsync(expression);
        }

        public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression)
        {
            return await _repository.FirstOrDefaultAsync(expression);
        }

        public virtual async Task<bool> ExistsAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity != null;
        }

        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> expression)
        {
            return await _repository.AnyAsync(expression);
        }

        public virtual async Task<int> CountAsync()
        {
            return await _repository.CountAsync();
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>> expression)
        {
            return await _repository.CountAsync(expression);
        }

        public virtual async Task<T> CreateAsync(T entity)
        {
            var result = await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            return result;
        }

        public virtual async Task<IEnumerable<T>> CreateRangeAsync(IEnumerable<T> entities)
        {
            var result = await _repository.AddRangeAsync(entities);
            await _repository.SaveChangesAsync();
            return result;
        }

        public virtual async Task<T> UpdateAsync(T entity)
        {
            var result = await _repository.UpdateAsync(entity);
            await _repository.SaveChangesAsync();
            return result;
        }

        public virtual async Task<IEnumerable<T>> UpdateRangeAsync(IEnumerable<T> entities)
        {
            var result = await _repository.UpdateRangeAsync(entities);
            await _repository.SaveChangesAsync();
            return result;
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (result)
            {
                await _repository.SaveChangesAsync();
            }
            return result;
        }

        public virtual async Task<bool> DeleteAsync(T entity)
        {
            var result = await _repository.DeleteAsync(entity);
            if (result)
            {
                await _repository.SaveChangesAsync();
            }
            return result;
        }

        public virtual async Task<bool> DeleteRangeAsync(IEnumerable<T> entities)
        {
            var result = await _repository.DeleteRangeAsync(entities);
            if (result)
            {
                await _repository.SaveChangesAsync();
            }
            return result;
        }

        public virtual async Task<IEnumerable<T>> GetPagedAsync(int page, int pageSize)
        {
            return await _repository.GetPagedAsync(page, pageSize);
        }

        public virtual async Task<IEnumerable<T>> GetPagedAsync(int page, int pageSize, Expression<Func<T, bool>> filter)
        {
            return await _repository.GetPagedAsync(page, pageSize, filter);
        }

        public virtual async Task<IEnumerable<T>> GetPagedAsync<TKey>(int page, int pageSize, Expression<Func<T, TKey>> orderBy, bool ascending = true)
        {
            return await _repository.GetPagedAsync(page, pageSize, orderBy, ascending);
        }

        public virtual async Task<IEnumerable<T>> GetPagedAsync<TKey>(int page, int pageSize, Expression<Func<T, bool>> filter, Expression<Func<T, TKey>> orderBy, bool ascending = true)
        {
            return await _repository.GetPagedAsync(page, pageSize, filter, orderBy, ascending);
        }
    }
}
