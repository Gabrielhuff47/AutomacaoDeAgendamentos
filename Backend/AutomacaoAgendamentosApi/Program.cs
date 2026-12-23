using AutomacaoAgendamentos.Domain.Interfaces;
using AutomacaoAgendamentos.Infrastructure.DataContext;
using AutomacaoAgendamentos.Infrastructure.Repositories;
using AutomacaoAgendamentos.Infrastructure.Security;
using AutomacaoAgendamentos.Service.Interfaces;
using AutomacaoAgendamentos.Service.Services;
using AutomacaoAgendamentosApi.Security;
using DefaultNamespace;
using FastEndpoints;
using FastEndpoints.Security;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// JWT
var secaoJwt = builder.Configuration.GetSection("Jwt");
builder.Services.Configure<JwtConfiguracao>(secaoJwt);

var chaveAssinatura = secaoJwt["ChaveAssinatura"];
if (string.IsNullOrWhiteSpace(chaveAssinatura))
    throw new InvalidOperationException("Configure 'Jwt:ChaveAssinatura' no appsettings.json.");

builder.Services
    .AddAuthenticationJwtBearer(s => s.SigningKey = chaveAssinatura)
    .AddAuthorization()
    .AddFastEndpoints()
    .SwaggerDocument(o =>
    {
        o.DocumentSettings = s =>
        {
            s.Title = "Agenda Automatizada API";
            s.Version = "v1";
        };
    });

builder.Services.AddOpenApi();

builder.Services.AddCors(opcoes => opcoes.AddPolicy("Front", politica => politica
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddDbContext<AgendaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ISenhaHasher, BCryptSenhaHasher>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IAutenticacaoService, AutenticacaoService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IProfissionalService, ProfissionalService>();
builder.Services.AddScoped<IProfissionalRepository, ProfissionalRepository>();
builder.Services.AddScoped<IServicoService, ServicoService>();
builder.Services.AddScoped<IServicoRepository, ServicoRepository>();
builder.Services.AddScoped<IAgendaService, AgendaService>();
builder.Services.AddScoped<IAgendaRepository, AgendaRepository>();
builder.Services.AddScoped<IAgendamentoService, AgendamentoService>();
builder.Services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors("Front");

// A ordem importa: autenticação e autorização antes dos endpoints.
app.UseAuthentication();
app.UseAuthorization();
app.UseFastEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerGen();
}

app.Run();
