namespace ExpoCbtApi.Shared.Entities;

public abstract class LookupEntity
{
    public int Id { get; set; }
      public required string Name { get; set; }
      public string? Description { get; set; }

}