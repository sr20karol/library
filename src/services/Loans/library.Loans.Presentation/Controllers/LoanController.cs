using library.Loans.Application.Services;
using library.Loans.Domain.Identifiers;
using Microsoft.AspNetCore.Mvc;

namespace library.Loans.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateLoan(
        [FromBody] CreateLoanRequest request)
    {
        var result = await _loanService.CreateLoanAsync(
            new ReaderId(request.ReaderId),
            new BookCopyId(request.BookCopyId),
            request.StartDate,
            request.DueDate);

        return CreatedAtAction(
            nameof(GetLoan),
            new { id = result.Id },
            result);
    }

    [HttpPost("{id:guid}/extend")]
    public async Task<IActionResult> ExtendLoan(
        Guid id,
        [FromBody] ExtendLoanRequest request)
    {
        await _loanService.ExtendLoanAsync(
            new LoanId(id),
            request.Days);

        return NoContent();
    }

    [HttpPost("{id:guid}/return")]
    public async Task<IActionResult> ReturnLoan(Guid id)
    {
        await _loanService.ReturnLoanAsync(new LoanId(id));

        return NoContent();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetLoan(Guid id)
    {
        var result = await _loanService.GetLoanByIdAsync(
            new LoanId(id));

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllLoans()
    {
        var result = await _loanService.GetAllLoansAsync();

        return Ok(result);
    }
}

public record CreateLoanRequest(
    Guid ReaderId,
    Guid BookCopyId,
    DateTime StartDate,
    DateTime DueDate);

public record ExtendLoanRequest(int Days);