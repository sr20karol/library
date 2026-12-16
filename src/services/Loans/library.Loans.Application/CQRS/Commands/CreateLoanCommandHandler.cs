
using library.Loans.Application.DTOs;
using library.Loans.Application.Interfaces;
using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;

namespace library.Loans.Application.CQRS.Commands;

public sealed class CreateLoanCommandHandler
    : ICommandHandler<CreateLoanCommand, LoanDto>
{
    private readonly ILoanRepository _repository;

    public CreateLoanCommandHandler(ILoanRepository repository)
    {
        _repository = repository;
    }

    public async Task<LoanDto> HandleAsync(
        CreateLoanCommand command,
        CancellationToken cancellationToken = default)
    {
        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(command.ReaderId),
            new BookCopyId(command.BookCopyId),
            new LoanPeriod(command.StartDate, command.DueDate));

        await _repository.AddAsync(loan);

        return new LoanDto
        {
            Id = loan.Id.Value,
            ReaderId = loan.ReaderId.Value,
            BookCopyId = loan.BookCopyId.Value,
            Status = loan.Status,
            StartDate = loan.Period.StartDate,
            DueDate = loan.Period.DueDate,
            ExtensionCount = loan.ExtensionCount
        };
    }
}
