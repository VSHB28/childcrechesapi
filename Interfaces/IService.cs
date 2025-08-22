namespace ChildApp_BRD.Interfaces
{
    /// <summary>
    /// Generic service interface for business logic layer
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <typeparam name="TDto">DTO type</typeparam>
    /// <typeparam name="TCreateDto">Create DTO type</typeparam>
    /// <typeparam name="TUpdateDto">Update DTO type</typeparam>
    public interface IService<T, TDto, TCreateDto, TUpdateDto> 
        where T : class
        where TDto : class
        where TCreateDto : class
        where TUpdateDto : class
    {
        Task<IEnumerable<TDto>> GetAllAsync();
        Task<TDto?> GetByIdAsync(int id);
        Task<TDto> CreateAsync(TCreateDto createDto);
        Task<TDto> UpdateAsync(int id, TUpdateDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<(IEnumerable<TDto> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
    }
}
