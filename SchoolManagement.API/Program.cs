using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Repositories;
using SchoolManagement.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null; // Keeps PascalCase output
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true; // Allows lowercase input
}); 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();


builder.Services.AddDbContext<SchoolManagement.Infrastructure.Persistence.AppDbContext>(options =>
    options.UseSqlite("Data Source= SchoolManagement.db"));


// Register repositories
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(
    typeof(SchoolManagement.Application.Handlers.EnrollStudentHandler).Assembly));

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
