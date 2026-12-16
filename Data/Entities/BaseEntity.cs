namespace ExpoCbtApi.Data.Entities;

public abstract class BaseEntity
{
    public int Guid { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }
}

public abstract class BaseEntityWithUser : BaseEntity
{
    public required string UserId { get; set; }
    public User? User { get; set; }
}