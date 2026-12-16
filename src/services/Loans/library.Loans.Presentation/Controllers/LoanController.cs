using library.Loans.Application.CQRS.Commands;
using library.Loans.Application.CQRS.Queries;
using Microsoft.AspNetCore.Mvc;

namespace library.Loans.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly CreateLoanCommandHandler _createLoanHandler;
    private readonly ExtendLoanCommandHandler _extendLoanHandler;
    private readonly ReturnLoanCommandHandler _returnLoanHandler;
    private readonly GetLoanByIdQueryHandler _getLoanByIdHandler;
    private readonly GetAllLoansQueryHandler _getAllLoansHandler;

    public LoansController(
        CreateLoanCommandHandler createLoanHandler,
        ExtendLoanCommandHandler extendLoanHandler,
        ReturnLoanCommandHandler returnLoanHandler,
        GetLoanByIdQueryHandler getLoanByIdHandler,
        GetAllLoansQueryHandler getAllLoansHandler)
    {
        _createLoanHandler = createLoanHandler;
        _extendLoanHandler = extendLoanHandler;
        _returnLoanHandler = returnLoanHandler;
        _getLoanByIdHandler = getLoanByIdHandler;
        _getAllLoansHandler = getAllLoansHandler;
    }

    [HttpPost]
    public async Task<IActionResult> CreateLoan(
        [FromBody] CreateLoanRequest request)
    {
        var command = new CreateLoanCommand(
            request.ReaderId,
            request.BookCopyId,
            request.StartDate,
            request.DueDate);

        var result = await _createLoanHandler.HandleAsync(command);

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
        var command = new ExtendLoanCommand(id, request.Days);

        await _extendLoanHandler.HandleAsync(command);

        return NoContent();
    }

    [HttpPost("{id:guid}/return")]
    public async Task<IActionResult> ReturnLoan(Guid id)
    {
        var command = new ReturnLoanCommand(id);

        await _returnLoanHandler.HandleAsync(command);

        return NoContent();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetLoan(Guid id)
    {
        var query = new GetLoanByIdQuery(id);

        var result = await _getLoanByIdHandler.HandleAsync(query);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllLoans()
    {
        var query = new GetAllLoansQuery();

        var result = await _getAllLoansHandler.HandleAsync(query);

        return Ok(result);
    }
}

public record CreateLoanRequest(
    Guid ReaderId,
    Guid BookCopyId,
    DateTime StartDate,
    DateTime DueDate);

public record ExtendLoanRequest(int Days);