using library.Loans.Application.DTOs;
using library.Loans.Application.Interfaces;
using library.Loans.Domain.Identifiers;

namespace library.Loans.Application.CQRS.Queries;

public sealed class GetLoanByIdQueryHandler
    : IQueryHandler<GetLoanByIdQuery, LoanDto?>
{
    private readonly ILoanRepository _repository;

    public GetLoanByIdQueryHandler(ILoanRepository repository)
    {
        _repository = repository;
    }

    public async Task<LoanDto?> HandleAsync(
        GetLoanByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var loan = await _repository.GetByIdReadOnlyAsync(
            new LoanId(query.LoanId));

        if (loan is null)
            return null;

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