namespace ExpoCbtApi.Features.Todos;
public class Todo
{
    public int UserId { get; set; }
    public int Id { get; set; }
    public required string Title { get; set; }
    public bool Completed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }
}
