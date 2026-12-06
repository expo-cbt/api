# Cheatsheet

```json
// appsettings.Development.json
{
  "ConnectionStrings": {
    "Default": "Host=your-project.supabase.co;Port=5432;Database=postgres;Username=postgres;Password=your-password"
  },
  "Jwt": {
    "Issuer": "my-api",
    "Audience": "my-api-clients",
    "Key": "replace-with-a-long-random-secret-at-least-32-chars"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

```cs
// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Add DbSets here as you create models, e.g.:
        // public DbSet<Order> Orders { get; set; }
    }
}
```

```cs
// Program.cs
using Microsoft.EntityFrameworkCore;
using api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
```

```sh
Api/
├── Features/
│   └── Orders/
│       ├── Commands/
│       │   ├── CreateOrderCommand.cs
│       │   └── CreateOrderCommandHandler.cs
│       ├── Queries/
│       │   ├── GetUserOrdersQuery.cs
│       │   └── GetUserOrdersQueryHandler.cs
│       └── OrdersController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Common/
│   └── Interfaces/
├── Program.cs
├── appsettings.json
└── Api.csproj
```
