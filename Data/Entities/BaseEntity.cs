namespace ExpoCbtApi.Data.Entities;

public class BaseEntity : AuditableEntity
{
    public Guid Id { get; set; }

}

public class BaseEntityWithUser : BaseEntity
{
    public Guid UserId { get; set; }
    // public User User { get; set; }
}