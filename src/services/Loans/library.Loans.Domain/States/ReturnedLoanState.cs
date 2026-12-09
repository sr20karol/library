using library.Loans.Domain.Entities;
using library.Loans.Domain.Enums;
using library.Loans.Domain.Exceptions;

namespace library.Loans.Domain.States;

public class ReturnedLoanState : ILoanState
{
    public LoanStatus Status => LoanStatus.Returned;

    public ILoanState Extend(
        Loan loan,
        int days,
        bool hasPendingReservation)
    {
        throw new LoanAlreadyClosedException(loan.Id);
    }

    public ILoanState MarkAsOverdue(
        Loan loan,
        DateTime currentDate)
    {
        return this;
    }

    public ILoanState Return(Loan loan, DateTime returnDate)
    {
        throw new LoanAlreadyClosedException(loan.Id);
    }

    public ILoanState ReportLost(Loan loan)
    {
        throw new LoanAlreadyClosedException(loan.Id);
    }
}