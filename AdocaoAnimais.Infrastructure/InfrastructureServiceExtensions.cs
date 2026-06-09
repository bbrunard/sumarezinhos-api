using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AdocaoAnimais.Domain.Interfaces;
using AdocaoAnimais.Infrastructure.Auth;
using AdocaoAnimais.Infrastructure.Data;
using AdocaoAnimais.Infrastructure.Repositories;
 

namespace AdocaoAnimais.Infrastructure
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
         {
        // EF Core + MySQL
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseMySql(connectionString,
                    ServerVersion.AutoDetect(connectionString),
                    b => b.MigrationsAssembly("AdocaoAnimais.Infrastructure")));
    
            // Repositórios e UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();
    
            // JWT Service
            services.AddScoped<IJwtService, JwtService>();
    
            return services;
        }
    }
}