using library.Loans.Domain.Enums;
using library.Loans.Domain.Identifiers;

namespace library.Loans.Application.DTOs;

public class LoanDto
{
    public Guid Id { get; set; }
    public Guid ReaderId { get; set; }
    public Guid BookCopyId { get; set; }
    public LoanStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public int ExtensionCount { get; set; }
}