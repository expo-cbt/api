using Microsoft.EntityFrameworkCore;
using ExpoCbtApi.Data;
using ExpoCbtApi.Features.Todos;

DotNetEnv.Env.Load();

// Creates the application builder and initializes configuration, logging, and dependency injection.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddHttpClient();

builder.Services.AddDbContext<AppDbContext>(options  =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<ITodoRepository, TodoRepository>();

// Builds the configured web application and prepares the HTTP request pipeline.
var app = builder.Build();

app.UseHttpsRedirection();
app.MapOpenApi();
app.MapControllers();

// Starts the application and listens for incoming HTTP requests.
app.Logger.LogWarning("Hello, Word!, {x}", builder.Configuration["App:Url"]);
app.Run();