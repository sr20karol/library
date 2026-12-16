using library.Loans.Application.DTOs;

namespace library.Loans.Application.CQRS.Commands;

public sealed record CreateLoanCommand(
    Guid ReaderId,
    Guid BookCopyId,
    DateTime StartDate,
    DateTime DueDate
) : ICommand<LoanDto>;