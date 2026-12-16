using library.Loans.Application.Interfaces;
using library.Loans.Domain.Identifiers;

namespace library.Loans.Application.CQRS.Commands;

public sealed class ExtendLoanCommandHandler
    : ICommandHandler<ExtendLoanCommand, bool>
{
    private readonly ILoanRepository _repository;

    public ExtendLoanCommandHandler(ILoanRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> HandleAsync(
        ExtendLoanCommand command,
        CancellationToken cancellationToken = default)
    {
        var loan = await _repository.GetByIdAsync(
            new LoanId(command.LoanId));

        if (loan is null)
        {
            throw new KeyNotFoundException("Loan not found.");
        }

        loan.Extend(command.Days);

        await _repository.UpdateAsync(loan);

        return true;
    }
}