
using library.Loans.Domain.Enums;
using library.Loans.Domain.Events;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;
using library.Loans.Domain.States;

namespace library.Loans.Domain.Entities;

public class Loan
{
    private readonly List<object> _domainEvents = new();

    private ILoanState _state = new ActiveLoanState();
    private Loan()
    {
        Period = null!;
    }

    public LoanId Id { get; }
    public ReaderId ReaderId { get; }
    public BookCopyId BookCopyId { get; }

    public LoanStatus Status
    {
        get => _state.Status;

        private set
        {
            _state = value switch
            {
                LoanStatus.Active => new ActiveLoanState(),
                LoanStatus.Extended => new ExtendedLoanState(),
                LoanStatus.Overdue => new OverdueLoanState(),
                LoanStatus.Returned => new ReturnedLoanState(),
                LoanStatus.Lost => new LostLoanState(),
                _ => throw new ArgumentOutOfRangeException(nameof(value))
            };
        }
    }

    public LoanPeriod Period { get; private set; }

    public int ExtensionCount { get; private set; }

    public IReadOnlyCollection<object> DomainEvents =>
        _domainEvents.AsReadOnly();

    public Loan(
        LoanId id,
        ReaderId readerId,
        BookCopyId bookCopyId,
        LoanPeriod period)
    {
        if (id.Value == Guid.Empty)
            throw new ArgumentException("Loan ID cannot be empty.", nameof(id));

        if (readerId.Value == Guid.Empty)
            throw new ArgumentException("Reader ID cannot be empty.", nameof(readerId));

        if (bookCopyId.Value == Guid.Empty)
            throw new ArgumentException("Book copy ID cannot be empty.", nameof(bookCopyId));

        Id = id;
        ReaderId = readerId;
        BookCopyId = bookCopyId;
        Period = period ?? throw new ArgumentNullException(nameof(period));

        ExtensionCount = 0;
        _state = new ActiveLoanState();

        _domainEvents.Add(new LoanIssued(
            Id,
            ReaderId,
            BookCopyId,
            Period.StartDate,
            Period.DueDate));
    }

    public void Extend(int days, bool hasPendingReservation = false)
    {
        _state = _state.Extend(this, days, hasPendingReservation);
    }

    public void MarkAsOverdue(DateTime currentDate)
    {
        _state = _state.MarkAsOverdue(this, currentDate);
    }

    public void Return()
    {
        Return(DateTime.UtcNow);
    }

    public void Return(DateTime returnDate)
    {
        _state = _state.Return(this, returnDate);
    }

    public void ReportLost()
    {
        _state = _state.ReportLost(this);
    }

    internal void ApplyExtension(int days)
    {
        var previousDueDate = Period.DueDate;

        Period = Period.ExtendByDays(days);
        ExtensionCount++;

        _domainEvents.Add(new LoanExtended(
            Id,
            previousDueDate,
            Period.DueDate));
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
