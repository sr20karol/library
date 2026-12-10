using library.Loans.Application.DTOs;
using library.Loans.Application.Interfaces;
using library.Loans.Application.Services;
using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;

namespace library.Loans.Application.Services;

public class LoanService : ILoanService
{
    private readonly ILoanRepository _repository;

    public LoanService(ILoanRepository repository)
    {
        _repository = repository;
    }

    public async Task<LoanDto> CreateLoanAsync(
        ReaderId readerId,
        BookCopyId bookCopyId,
        DateTime startDate,
        DateTime dueDate)
    {
        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            readerId,
            bookCopyId,
            new LoanPeriod(startDate, dueDate));

        await _repository.AddAsync(loan);

        return MapToDto(loan);
    }

    public async Task ExtendLoanAsync(LoanId loanId, int days)
    {
        var loan = await _repository.GetByIdAsync(loanId);

        if (loan is null)
        {
            throw new KeyNotFoundException("Loan not found.");
        }

        loan.Extend(days);

        await _repository.UpdateAsync(loan);
    }

    public async Task ReturnLoanAsync(LoanId loanId)
    {
        var loan = await _repository.GetByIdAsync(loanId);

        if (loan is null)
        {
            throw new KeyNotFoundException("Loan not found.");
        }

        loan.Return();

        await _repository.UpdateAsync(loan);
    }

    public async Task<LoanDto?> GetLoanByIdAsync(LoanId loanId)
    {
        var loan = await _repository.GetByIdAsync(loanId);

        return loan is null ? null : MapToDto(loan);
    }

    private static LoanDto MapToDto(Loan loan)
    {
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

    public async Task<IReadOnlyList<LoanDto>> GetAllLoansAsync()
    {
        var loans = await _repository.GetAllAsync();

        return loans.Select(MapToDto).ToList();
    }
}