using Microsoft.EntityFrameworkCore;
using ExpoCbtApi.Data;
using ExpoCbtApi.Shared.Extensions;
using ExpoCbtApi.Features.Todos;

DotNetEnv.Env.Load();

// Creates the application builder and initializes configuration, logging, and dependency injection.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddSwaggerDocsExtension(builder.Configuration);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
    .UseSnakeCaseNamingConvention());


builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<ITodoRepository, TodoRepository>();

// Builds the configured web application and prepares the HTTP request pipeline.
var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.MapOpenApi();
app.MapControllers();
app.UseSwaggerDocsExtension();

// Starts the application and listens for incoming HTTP requests.
app.Logger.LogWarning("Hello, Word!, {x}", builder.Configuration["AppInfo:Api:Build"]);
app.Run();