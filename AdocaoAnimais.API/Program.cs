using AdocaoAnimais.Application;
using AdocaoAnimais.Infrastructure;
using AdocaoAnimais.API.Extensions;
using AdocaoAnimais.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// ── Serviços ──────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Camadas da aplicação
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// Auth JWT
builder.Services.AddJwtAuthentication(builder.Configuration);

// Swagger com suporte JWT
builder.Services.AddSwaggerWithJwt();

// Health Check
builder.Services.AddHealthChecksConfig(builder.Configuration);

// CORS — Angular (desenvolvimento e produção)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        var origins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? new[] { "http://localhost:4200" };

        policy.WithOrigins(origins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ── Pipeline ──────────────────────────────────────────────────────
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseHealthChecksConfig();

// Aplica migrations automaticamente ao iniciar
app.ApplyMigrations();

app.Run();