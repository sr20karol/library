using library.Loans.Domain.Entities;
using library.Loans.Domain.Enums;
using library.Loans.Domain.Exceptions;

namespace library.Loans.Domain.States;

public class ActiveLoanState : ILoanState
{
    public LoanStatus Status => LoanStatus.Active;

    public ILoanState Extend(
        Loan loan,
        int days,
        bool hasPendingReservation)
    {
        if (hasPendingReservation)
        {
            throw new LoanExtensionNotAllowedException(
                2,
                loan.ExtensionCount);
        }

        if (loan.ExtensionCount >= 2)
        {
            throw new LoanExtensionNotAllowedException(
                2,
                loan.ExtensionCount);
        }

        loan.ApplyExtension(days);

        return new ExtendedLoanState();
    }

    public ILoanState MarkAsOverdue(
        Loan loan,
        DateTime currentDate)
    {
        if (currentDate <= loan.Period.DueDate)
        {
            return this;
        }

        return new OverdueLoanState();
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