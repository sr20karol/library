using library.Loans.Application.CQRS.Queries;
using library.Loans.Application.Interfaces;
using library.Loans.Domain.Entities;
using library.Loans.Domain.Enums;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;
using Moq;

namespace library.Loans.Application.Tests.CQRS.Handlers;

public class GetLoanByIdQueryHandlerTests
{
    private readonly Mock<ILoanRepository> _repositoryMock = new();

    [Fact]
    public async Task HandleAsync_WithExistingLoan_ReturnsLoanDto()
    {
        // Arrange
        var loanId = new LoanId(Guid.NewGuid());
        var readerId = new ReaderId(Guid.NewGuid());
        var bookCopyId = new BookCopyId(Guid.NewGuid());

        var loan = new Loan(
            loanId,
            readerId,
            bookCopyId,
            new LoanPeriod(
                new DateTime(2026, 1, 1),
                new DateTime(2026, 1, 15)));

        _repositoryMock
            .Setup(repository => repository.GetByIdReadOnlyAsync(loanId))
            .ReturnsAsync(loan);

        var handler = new GetLoanByIdQueryHandler(
            _repositoryMock.Object);

        var query = new GetLoanByIdQuery(loanId.Value);

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(loanId.Value, result.Id);
        Assert.Equal(readerId.Value, result.ReaderId);
        Assert.Equal(bookCopyId.Value, result.BookCopyId);
        Assert.Equal(LoanStatus.Active, result.Status);
        Assert.Equal(new DateTime(2026, 1, 1), result.StartDate);
        Assert.Equal(new DateTime(2026, 1, 15), result.DueDate);
        Assert.Equal(0, result.ExtensionCount);

        _repositoryMock.Verify(
            repository => repository.GetByIdReadOnlyAsync(loanId),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithNonExistingLoan_ReturnsNull()
    {
        // Arrange
        var loanId = new LoanId(Guid.NewGuid());

        _repositoryMock
            .Setup(repository => repository.GetByIdReadOnlyAsync(loanId))
            .ReturnsAsync((Loan?)null);

        var handler = new GetLoanByIdQueryHandler(
            _repositoryMock.Object);

        var query = new GetLoanByIdQuery(loanId.Value);

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.Null(result);
    }
}