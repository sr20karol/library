using library.Loans.Domain.Entities;
using library.Loans.Domain.Enums;
using library.Loans.Domain.Exceptions;

namespace library.Loans.Domain.States;

public class ExtendedLoanState : ILoanState
{
    public LoanStatus Status => LoanStatus.Extended;

    public ILoanState Extend(
        Loan loan,
        int days,
        bool hasPendingReservation)
    {
        if (hasPendingReservation || loan.ExtensionCount >= 2)
        {
            throw new LoanExtensionNotAllowedException(
                2,
                loan.ExtensionCount);
        }

        loan.ApplyExtension(days);

        return this;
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