using Microsoft.EntityFrameworkCore;
using AgendaAtendimentos.Data;
using AgendaAtendimentos.Services;
using AgendaAtendimentos.Services.Interfaces;
using AgendaAtendimentos.Repositories;
using AgendaAtendimentos.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Configuração do banco de dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// Registro dos repositorios 
// TODO: Confirmar o registro AgendamentoRepository

// Registro dos Services
builder.Services.AddScoped<IStatusAgendamentoService, StatusAgendamentoService>();

// Configuração dos services
builder.Services.AddControllers();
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
