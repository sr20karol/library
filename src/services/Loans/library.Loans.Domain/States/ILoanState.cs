using library.Loans.Domain.Entities;
using library.Loans.Domain.Enums;

namespace library.Loans.Domain.States;

public interface ILoanState
{
    LoanStatus Status { get; }

    ILoanState Extend(
        Loan loan,
        int days,
        bool hasPendingReservation);

    ILoanState MarkAsOverdue(
        Loan loan,
        DateTime currentDate);

    ILoanState Return(
        Loan loan,
        DateTime returnDate);

    ILoanState ReportLost(Loan loan);
}