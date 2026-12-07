namespace ExpoCbtApi.Features.Todos;

public class TodoRepository(IHttpClientFactory httpCF) : ITodoRepository
{
    private const string BaseUrl = "https://jsonplaceholder.typicode.com";
    private readonly IHttpClientFactory _httpCF = httpCF;

    public async Task<IEnumerable<Todo>> GetAllAsync(CancellationToken ct = default)
    {
        var url = $"{BaseUrl}/todos";
        var http = _httpCF.CreateClient();
        var data = await http.GetFromJsonAsync<IEnumerable<Todo>>(url, ct);
        return data ?? [];
    }
}