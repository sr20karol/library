namespace library.Loans.Application.CQRS.Commands;

public sealed record ExtendLoanCommand(
    Guid LoanId,
    int Days
) : ICommand<bool>;