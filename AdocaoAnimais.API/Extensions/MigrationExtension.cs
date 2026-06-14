using AdocaoAnimais.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AdocaoAnimais.API.Extensions;

public static class MigrationExtension
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILogger<ApplicationDbContext>>();
        try
        {
            var db = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();
            var pending = db.Database.GetPendingMigrations().ToList();
            if (pending.Any())
            {
                logger.LogInformation(
                    "Aplicando {Count} migration(s)...", pending.Count);
                db.Database.Migrate();
                logger.LogInformation("Migrations aplicadas com sucesso.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao aplicar migrations.");
            throw;
        }
    }
}