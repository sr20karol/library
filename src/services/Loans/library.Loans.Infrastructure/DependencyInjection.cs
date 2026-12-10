
using library.Loans.Application.Interfaces;
using library.Loans.Infrastructure.Persistence;
using library.Loans.Infrastructure.Persistence.Repositories;
using library.Loans.Infrastructure.Persistence.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace library.Loans.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var provider = configuration["Persistence:Provider"];

        services.AddDbContext<LoansDbContext>(options =>
        {
            if (provider == "SqlServer")
            {
                var connectionString =
                    configuration.GetConnectionString("LoansDb");

                options.UseSqlServer(connectionString);
            }
            else if (provider == "InMemory")
            {
                options.UseInMemoryDatabase("LoansDatabase");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Unsupported database provider: {provider}");
            }
        });

        services.AddScoped<ILoanRepository, EfLoanRepository>();
        services.AddScoped<ILoanDataSeeder, LoanDataSeeder>();

        return services;
    }
}
