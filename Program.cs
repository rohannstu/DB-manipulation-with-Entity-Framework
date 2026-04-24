using LibrayAPI.Data;
using LibrayAPI.Data.Interceptors;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = "Host=localhost;Port=5433;Username=postgres;Password=postgres;Database=LibraryDb";

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddDbContext<LibraryDbContext>(options =>
{
    options.UseNpgsql(connectionString);
    options.AddInterceptors(new AuditInterceptor());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();


