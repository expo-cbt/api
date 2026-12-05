namespace ExpoCbtApi.Shared.Abstractions;

/// <summary>
/// Base service interface - can be inherited by feature services
/// </summary>
public interface IService
{
    // Marker interface for dependency injection
    // Or add common methods here
}

/// <summary>
/// Generic service interface for entity operations
/// </summary>
public interface IService<TRequest, TResponse> : IService where TRequest : class where TResponse : class
{
    Task<TResponse?> GetAsync(int id);
    Task<IEnumerable<TResponse>> GetAllAsync();
    Task<TResponse> CreateAsync(TRequest request);
    Task<TResponse?> UpdateAsync(int id, TRequest request);
    Task<bool> DeleteAsync(int id);
}
