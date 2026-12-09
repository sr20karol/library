using library.Loans.Domain.Identifiers;

namespace library.Loans.Domain.Events;

public record LoanExtended(
    LoanId LoanId,
    DateTime PreviousDueDate,
    DateTime NewDueDate);