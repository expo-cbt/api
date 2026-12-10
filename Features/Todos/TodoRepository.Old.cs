using ExpoCbtApi.Data.Entities;
using ExpoCbtApi.Features.Todos.DTOs;

namespace ExpoCbtApi.Features.Todos;

public class TodoRepositoryOld(IHttpClientFactory httpClientFactory) : ITodoRepository
{
    private const string Url = "https://jsonplaceholder.typicode.com/todos";
    private readonly HttpClient _http = httpClientFactory.CreateClient();

    public async Task<IEnumerable<Todo>> GetAllQuery(CancellationToken ct = default)
    {
        var data = await _http.GetFromJsonAsync<IEnumerable<Todo>>(Url, ct);
        return data ?? [];
    }

    public async Task<Todo> CreateCommand(CreateTodoPayload payload, CancellationToken ct = default)
    {
        var res = await _http.PostAsJsonAsync(Url, payload, ct);

        if (!res.IsSuccessStatusCode)
            throw new HttpRequestException();

        var data = await res.Content.ReadFromJsonAsync<Todo>(ct);

        return data ?? throw new InvalidOperationException();
    }
}