namespace library.Loans.Domain.ValueObjects;

public sealed class LoanPeriod
{
    public DateTime StartDate { get; }
    public DateTime DueDate { get; }

    public LoanPeriod(DateTime startDate, DateTime dueDate)
    {
        if (dueDate <= startDate)
        {
            throw new ArgumentException(
                "Due date must be after start date.",
                nameof(dueDate));
        }

        if (dueDate - startDate > TimeSpan.FromDays(90))
        {
            throw new ArgumentException(
                "Loan period cannot exceed 90 days.",
                nameof(dueDate));
        }

        StartDate = startDate;
        DueDate = dueDate;
    }

    public LoanPeriod ExtendByDays(int days)
    {
        if (days <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(days),
                "Extension must be greater than zero.");
        }

        return new LoanPeriod(StartDate, DueDate.AddDays(days));
    }
}