using desafio_tecnico.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace desafio_tecnico.domain.data.configuration;

public static class MigrationsExtension
{
    private const int MaxRetry = 2;
    private const int DelayBetweenRetries = 2000;

    public static async Task RunMigrations(this IServiceProvider service)
    {
        using var scope = service.CreateScope();
        var services = scope.ServiceProvider;

        for (var attempt = 0; attempt < MaxRetry; attempt++)
        {
            try
            {
                var context = services.GetRequiredService<Context>();

                var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    Console.WriteLine("Há migrações pendentes. Aplicando migrações...");
                    await context.Database.MigrateAsync();
                }
                else
                {
                    Console.WriteLine("Nenhuma migração pendente.");
                }

                break;
            }
            catch (PostgresException e)
            {
                if (e.SqlState == "42P07")
                {
                    Console.WriteLine("Erro: uma tabela já existe. Abortando migrações...");
                    throw;
                }

                if (attempt < MaxRetry - 1)
                {
                    Console.WriteLine($"Falha na tentativa {attempt + 1}. Retentando em {DelayBetweenRetries}ms...");
                    await Task.Delay(DelayBetweenRetries);
                }
                else
                {
                    throw;
                }
            }
        }
    }
}