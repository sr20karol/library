using library.Loans.Domain.Entities;
using library.Loans.Domain.Enums;
using library.Loans.Domain.Exceptions;

namespace library.Loans.Domain.States;

public class OverdueLoanState : ILoanState
{
    public LoanStatus Status => LoanStatus.Overdue;

    public ILoanState Extend(
        Loan loan,
        int days,
        bool hasPendingReservation)
    {
        throw new OverdueLoanCannotBeExtendedException(loan.Id);
    }

    public ILoanState MarkAsOverdue(
        Loan loan,
        DateTime currentDate)
    {
        return this;
    }

    public ILoanState Return(Loan loan, DateTime returnDate)
    {
        return new ReturnedLoanState();
    }

    public ILoanState ReportLost(Loan loan)
    {
        return new LostLoanState();
    }
}