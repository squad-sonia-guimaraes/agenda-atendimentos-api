using Microsoft.EntityFrameworkCore;
using AgendaAtendimentos.Data;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Repositories;
using AgendaAtendimentos.Services.Interface;
using AgendaAtendimentos.Services;
using AgendaAtendimentos.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Configuração do banco de dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddScoped<IExpedienteRepository, ExpedienteRepository>();


// Configuração dos serviços
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IExpedienteService, ExpedienteService>();
builder.Services.AddScoped<IUsuarioLogadoService, UsuarioLogadoService>();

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
