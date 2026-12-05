namespace ExpoCbtApi.Shared.Abstractions;

/// <summary>
/// Base repository interface for generic CRUD operations
/// Features can inherit from this for common functionality
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> CreateAsync(T entity);
    Task<T?> UpdateAsync(int id, T entity);
    Task<bool> DeleteAsync(int id);
}
