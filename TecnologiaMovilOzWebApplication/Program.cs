using Microsoft.EntityFrameworkCore;
using TecnologiaMovilOzWebApplication.Infrastructure.Database;
using TecnologiaMovilOzWebApplication.Infrastructure.Interface;
using TecnologiaMovilOzWebApplication.Infrastructure.Repos;

// Luis Felipe Ortiz 20231900242
var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<MovilesDbContext>(
    options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DbConnectionString"
        )
    )
 );
builder.Services.AddScoped<
    IMovilRepository, MovilRepository>();

builder.Services.AddScoped<
    ICategoriasRepositorys, CategoriaRepository>();

builder.Services.AddScoped<
    IMarcasRepository, MarcaRepository>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
