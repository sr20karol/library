using library.Loans.Application.DTOs;
using library.Loans.Application.Interfaces;

namespace library.Loans.Application.CQRS.Queries;

public sealed class GetAllLoansQueryHandler
    : IQueryHandler<GetAllLoansQuery, IReadOnlyList<LoanDto>>
{
    private readonly ILoanRepository _repository;

    public GetAllLoansQueryHandler(ILoanRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<LoanDto>> HandleAsync(
        GetAllLoansQuery query,
        CancellationToken cancellationToken = default)
    {
        var loans = await _repository.GetAllAsync();

        return loans.Select(loan => new LoanDto
        {
            Id = loan.Id.Value,
            ReaderId = loan.ReaderId.Value,
            BookCopyId = loan.BookCopyId.Value,
            Status = loan.Status,
            StartDate = loan.Period.StartDate,
            DueDate = loan.Period.DueDate,
            ExtensionCount = loan.ExtensionCount
        }).ToList();
    }
}