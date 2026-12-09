using library.Loans.Domain.Identifiers;

namespace library.Loans.Domain.Events;

public record LoanIssued(
    LoanId LoanId,
    ReaderId ReaderId,
    BookCopyId BookCopyId,
    DateTime StartDate,
    DateTime DueDate);