using System.Reflection;
using System.Text;
using AgendaAtendimentos.Configuration;
using AgendaAtendimentos.Data;
using AgendaAtendimentos.Repositories;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Configuração do banco de dados
var databaseProvider = builder.Configuration["DatabaseProvider"]
    ?? "Sqlite";

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");

switch (databaseProvider.Trim().ToLowerInvariant())
{
    case "sqlite":
        builder.Services.AddDbContext<AppDbContext>(
            options => options.UseSqlite(connectionString));
        break;

    case "postgresql":
        builder.Services.AddDbContext<AppDbContextPostgreSql>(
            options => options.UseNpgsql(connectionString));

        builder.Services.AddScoped<AppDbContext>(
            provider => provider
                .GetRequiredService<AppDbContextPostgreSql>());
        break;

    default:
        throw new InvalidOperationException(
            $"Provedor de banco de dados inválido: {databaseProvider}");
}


// Registro dos Repositories
builder.Services.AddScoped<IProfissionalRepository, ProfissionalRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IExpedienteRepository, ExpedienteRepository>();
builder.Services.AddScoped<IServicoRepository, ServicoRepository>();
builder.Services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();

// Registro dos Services
builder.Services.AddHttpContextAccessor();

// Relógio no fuso da agenda (não no fuso do servidor)
builder.Services.AddSingleton<TimeProvider>(_ =>
{
    var fuso = builder.Configuration[TimeProviderFusoAgenda.ChaveConfiguracao]
        ?? TimeProviderFusoAgenda.FusoPadrao;

    return new TimeProviderFusoAgenda(TimeZoneInfo.FindSystemTimeZoneById(fuso));
});

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IExpedienteService, ExpedienteService>();
builder.Services.AddScoped<IUsuariaLogadaService, UsuariaLogadaService>();
builder.Services.AddScoped<IStatusAgendamentoService, StatusAgendamentoService>();
builder.Services.AddScoped<IServicoService, ServicoService>();
builder.Services.AddScoped<IAgendamentoService, AgendamentoService>();
builder.Services.AddScoped<IFaturamentoService, FaturamentoService>();

// Configuração do CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAngular", policy =>
    {
        var origensPermitidas = builder.Configuration
            .GetSection("Cors:OrigensPermitidas")
            .Get<string[]>() ?? [];

        policy.WithOrigins(origensPermitidas)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Tratamento de erros
builder.Services.AddProblemDetails();

// Health check para monitoramento da API
builder.Services.AddHealthChecks();

// Configuração dos Controllers
builder.Services.AddControllers();

// Configuração do JWT
builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.Secao))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;

        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.Key)),
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = "name"
        };
    });

// Proteção global das rotas
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Configuração do Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AgendaAtendimentos",
        Version = "v1",
        Description = "API para gestão de profissionais, clientes, serviços, expediente e agendamentos."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    // Autenticação JWT no Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Informe apenas o token JWT retornado em /api/auth/login."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

// Aplica as migrations pendentes ao iniciar (SQLite local e PostgreSQL em produção).
// Nos testes o ambiente é "Testing" e o banco é em memória, então não entra aqui.
if (!app.Environment.IsEnvironment("Testing"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

// Tratamento de exceções
app.UseExceptionHandler();

// Configuração do Swagger
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "AgendaAtendimentos v1");

    options.RoutePrefix = string.Empty;
});

// CORS antes do redirecionamento: o navegador não aceita redirect na pré-verificação (OPTIONS)
app.UseCors("PermitirAngular");

// Redirecionamento HTTPS
// Em Development o front chama http://localhost:5216
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Autenticação e autorização
app.UseAuthentication();
app.UseAuthorization();

// Mapeamento dos Controllers
app.MapControllers();

// Health check público para monitoramento no Render
app.MapHealthChecks("/health")
    .AllowAnonymous();

app.Run();

public partial class Program { }
