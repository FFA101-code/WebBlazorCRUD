using Microsoft.EntityFrameworkCore;
using Api.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorApp", policy =>
        policy.WithOrigins("https://localhost:7001", "http://localhost:5235")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors("BlazorApp");

app.UseAuthorization();

app.MapControllers();

app.Run();