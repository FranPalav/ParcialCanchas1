using Microsoft.EntityFrameworkCore;
using ParcialCanchas.Models;
using ParcialCanchas.Repositories.Implementations;
using ParcialCanchas.Repositories.Interfaces;
using ParcialCanchas.Services.Implementations;
using ParcialCanchas.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Agregamos DbContext con la cadena de conexión
builder.Services.AddDbContext<db_reservasContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Hacemos inyección de dependencias en repositories y services
builder.Services.AddScoped<ICanchaRepository, CanchaRepository>();
builder.Services.AddScoped<ICanchaService, CanchaService>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<IReservaService, ReservaService>();

builder.Services.AddControllers().AddJsonOptions(x =>
{
    x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();