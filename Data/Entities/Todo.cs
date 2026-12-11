namespace ExpoCbtApi.Data.Entities;

public class Todo : BaseEntityWithUser
{
    public required string Title { get; set; }
    public bool Completed { get; set; }
}
