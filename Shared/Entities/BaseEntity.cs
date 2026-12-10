namespace ExpoCbtApi.Shared.Entities;
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}

public abstract class BaseEntityWithUser : BaseEntity
{
    public Guid UserId { get; set; }
    // public User User { get; set; }
}