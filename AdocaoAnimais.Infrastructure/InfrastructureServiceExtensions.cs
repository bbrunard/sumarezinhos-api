using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AdocaoAnimais.Domain.Interfaces;
using AdocaoAnimais.Infrastructure.Auth;
using AdocaoAnimais.Infrastructure.Data;
using AdocaoAnimais.Infrastructure.Repositories;

namespace AdocaoAnimais.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // PostgreSQL (Supabase) — substituindo MySQL/Pomelo
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        Console.WriteLine("=== CONNECTION STRING ===");
        Console.WriteLine(connectionString);
        Console.WriteLine("=========================");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString,
                b => b.MigrationsAssembly("AdocaoAnimais.Infrastructure")));

        // Repositórios e UnitOfWork
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // JWT Service
        services.AddScoped<IJwtService, JwtService>();

        return services;
    }
}