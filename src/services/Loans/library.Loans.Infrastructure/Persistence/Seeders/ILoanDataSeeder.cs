namespace library.Loans.Infrastructure.Persistence.Seeders;

public interface ILoanDataSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}