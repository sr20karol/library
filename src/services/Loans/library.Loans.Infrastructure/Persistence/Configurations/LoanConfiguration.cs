
using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace library.Loans.Infrastructure.Persistence.Configurations;

internal sealed class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("Loans");

        builder.HasKey(x => x.Id);

        // Strongly typed identifiers
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => new LoanId(value))
            .ValueGeneratedNever();

        builder.Property(x => x.ReaderId)
            .HasConversion(
                id => id.Value,
                value => new ReaderId(value));

        builder.Property(x => x.BookCopyId)
            .HasConversion(
                id => id.Value,
                value => new BookCopyId(value));

        // Loan status
        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        // Value Object: LoanPeriod
        builder.OwnsOne(x => x.Period, period =>
        {
            period.Property(p => p.StartDate)
                .HasColumnName("StartDate")
                .IsRequired();

            period.Property(p => p.DueDate)
                .HasColumnName("DueDate")
                .IsRequired();
        });

        builder.Navigation(x => x.Period).IsRequired();

        // Domain events are not persisted
        builder.Ignore(x => x.DomainEvents);
    }
}
