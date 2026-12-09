using Microsoft.EntityFrameworkCore;
using ExpoCbtApi.Features.Todos;

namespace ExpoCbtApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Todo> Todos => Set<Todo>();
}