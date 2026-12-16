using library.Loans.Domain.Exceptions;
using library.Loans.Domain.Identifiers;

namespace library.Loans.Domain.Exceptions;

public sealed class OverdueLoanCannotBeExtendedException : DomainException
{
    public LoanId LoanId { get; }

    public OverdueLoanCannotBeExtendedException(LoanId loanId)
        : base(
            "OVERDUE_LOAN_CANNOT_BE_EXTENDED",
            "An overdue loan cannot be extended.")
    {
        LoanId = loanId;
    }
}