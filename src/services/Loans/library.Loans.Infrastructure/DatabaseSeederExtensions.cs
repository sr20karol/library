using library.Loans.Infrastructure.Persistence.Seeders;
using Microsoft.Extensions.DependencyInjection;

namespace library.Loans.Infrastructure;

public static class DatabaseSeederExtensions
{
    public static async Task SeedDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var seeder = scope.ServiceProvider
            .GetRequiredService<ILoanDataSeeder>();

        await seeder.SeedAsync(cancellationToken);
    }
}