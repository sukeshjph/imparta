using System.Text.Json.Serialization;
using TaskApi.Repositories;
using TaskApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add controllers with JSON enum string conversion
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// AutoMapper
builder.Services.AddAutoMapper(typeof(TaskApi.Mappings.MappingProfile));

// Repository - Singleton (single in-memory store)
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

// Services - Scoped (new instance per request)
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IProfileService, ProfileService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCors();
app.MapControllers();

app.Run();

// Make Program accessible to integration tests
public partial class Program { }
