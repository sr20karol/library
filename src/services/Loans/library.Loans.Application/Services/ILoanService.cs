using library.Loans.Domain.Identifiers;
using library.Loans.Application.DTOs;

namespace library.Loans.Application.Services;

public interface ILoanService
{
    Task<LoanDto> CreateLoanAsync(
        ReaderId readerId,
        BookCopyId bookCopyId,
        DateTime startDate,
        DateTime dueDate);

    Task ExtendLoanAsync(LoanId loanId, int days);

    Task ReturnLoanAsync(LoanId loanId);

    Task<LoanDto?> GetLoanByIdAsync(LoanId loanId);

    Task<IReadOnlyList<LoanDto>> GetAllLoansAsync();
}