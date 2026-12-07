namespace ExpoCbtApi.Features.Todos;

public interface ITodoRepository
{
    Task<IEnumerable<Todo>> GetAllAsync(CancellationToken ct = default);
}
