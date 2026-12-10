
using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;
using library.Loans.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace library.Loans.Infrastructure.Persistence.Seeders;

internal sealed class LoanDataSeeder : ILoanDataSeeder
{

    private static readonly Guid FirstLoanId =
    Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    private static readonly Guid SecondLoanId =
        Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    private static readonly Guid ReaderOneId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly Guid ReaderTwoId =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static readonly Guid BookCopyOneId =
        Guid.Parse("33333333-3333-3333-3333-333333333333");

    private static readonly Guid BookCopyTwoId =
        Guid.Parse("44444444-4444-4444-4444-444444444444");

    private readonly LoansDbContext _context;
    private readonly ILogger<LoanDataSeeder> _logger;

    public LoanDataSeeder(
        LoansDbContext context,
        ILogger<LoanDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (_context.Database.IsRelational())
        {
            await _context.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            await _context.Database.EnsureCreatedAsync(cancellationToken);
        }

        if (await _context.Loans.AnyAsync(cancellationToken))
        {
            _logger.LogInformation(
                "Database already contains loans. Skipping LoanDataSeeder.");

            return;
        }

        var today = DateTime.UtcNow.Date;

        var firstLoan = new Loan(
            new LoanId(FirstLoanId),
            new ReaderId(ReaderOneId),
            new BookCopyId(BookCopyOneId),
            new LoanPeriod(today, today.AddDays(14)));

        var secondLoan = new Loan(
            new LoanId(SecondLoanId),
            new ReaderId(ReaderTwoId),
            new BookCopyId(BookCopyTwoId),
            new LoanPeriod(today, today.AddDays(30)));

        await _context.Loans.AddRangeAsync(
            [firstLoan, secondLoan],
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Seeded 2 initial loans.");
    }
}
