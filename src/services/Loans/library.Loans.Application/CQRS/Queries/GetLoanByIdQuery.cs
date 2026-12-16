using library.Loans.Application.DTOs;

namespace library.Loans.Application.CQRS.Queries;

public sealed record GetLoanByIdQuery(Guid LoanId)
    : IQuery<LoanDto?>;