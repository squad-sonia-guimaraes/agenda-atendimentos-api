using Microsoft.EntityFrameworkCore;
using AgendaAtendimentos.Data;
using AgendaAtendimentos.Repositories;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using AgendaAtendimentos.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Configuracao do banco de dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// Registro dos Repositories
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();

// Registro dos Services
builder.Services.AddScoped<IClienteService, ClienteService>();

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

// TODO: Revisar após Dev 1.
// Confirmar config JWT e adicionar app.UseAuthentication() antes de app.UseAuthorization().
app.UseAuthorization();

app.MapControllers();

app.Run();
