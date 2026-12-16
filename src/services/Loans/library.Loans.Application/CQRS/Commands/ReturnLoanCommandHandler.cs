using library.Loans.Application.Interfaces;
using library.Loans.Domain.Identifiers;

namespace library.Loans.Application.CQRS.Commands;

public sealed class ReturnLoanCommandHandler
    : ICommandHandler<ReturnLoanCommand, bool>
{
    private readonly ILoanRepository _repository;

    public ReturnLoanCommandHandler(ILoanRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> HandleAsync(
        ReturnLoanCommand command,
        CancellationToken cancellationToken = default)
    {
        var loan = await _repository.GetByIdAsync(
            new LoanId(command.LoanId));

        if (loan is null)
        {
            throw new KeyNotFoundException("Loan not found.");
        }

        loan.Return();

        await _repository.UpdateAsync(loan);

        return true;
    }
}