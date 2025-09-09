using Microsoft.EntityFrameworkCore;
using Pms.Api.Data;
using Pms.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

// EF Core
builder.Services.AddDbContext<PmsDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("PmsDb")));

//Repositories (implement tomorrow Day 2)
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ProjectRepository>();
//builder.Services.AddScoped<EmployeeRepository>();
//builder.Services.AddScoped<TaskRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS for Angular at 4200
builder.Services.AddCors(opt =>
  opt.AddPolicy("ng", p => p.WithOrigins("http://localhost:4200")
                            .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors("ng");
app.UseSwagger(); app.UseSwaggerUI();
app.MapControllers();
app.Run();
