using Microsoft.EntityFrameworkCore;
using FluentValidation;
using ExpoCbtApi.Config.Extensions;
using ExpoCbtApi.Data;
using ExpoCbtApi.Data.Entities;
using ExpoCbtApi.Data.Seeders;
using ExpoCbtApi.Features.Todos;
using ExpoCbtApi.Shared.Services;

DotNetEnv.Env.Load();

// Creates the application builder and initializes configuration, logging, and dependency injection.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddSwaggerDocsExtension(builder.Configuration);

builder.Services.AddDbContext<AppDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("Default"))
        .UseSeeding((context, _) => DatabaseSeeder.Seed(context))
        .UseAsyncSeeding((context, _, ct) => DatabaseSeeder.SeedAsync(context, ct))
        .UseSnakeCaseNamingConvention());

builder.Services
    .AddIdentityCore<User>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Builds the configured web application and prepares the HTTP request pipeline.
var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.MapOpenApi();
app.MapControllers();
app.UseSwaggerDocsExtension();

if (app.Environment.IsDevelopment())
{
    await using (var serviceScope = app.Services.CreateAsyncScope())
    await using (var dbContext = serviceScope.ServiceProvider.GetRequiredService<AppDbContext>())
    {
        await dbContext.Database.EnsureCreatedAsync();
    }
}

// Starts the application and listens for incoming HTTP requests.
app.Logger.LogWarning("Hello, Word!, {x}", builder.Configuration["AppInfo:Api:Build"]);
app.Run();