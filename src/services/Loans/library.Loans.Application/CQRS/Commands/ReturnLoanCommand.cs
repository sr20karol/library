namespace library.Loans.Application.CQRS.Commands;

public sealed record ReturnLoanCommand(
    Guid LoanId
) : ICommand<bool>;