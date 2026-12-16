using library.Loans.Domain.Exceptions;
using library.Loans.Domain.Identifiers;

namespace library.Loans.Domain.Exceptions;

public sealed class LoanAlreadyClosedException : DomainException
{
    public LoanId LoanId { get; }

    public LoanAlreadyClosedException(LoanId loanId)
        : base(
            "LOAN_ALREADY_CLOSED",
            "This loan has already been closed.")
    {
        LoanId = loanId;
    }
}