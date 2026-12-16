using library.Loans.Application.CQRS.Commands;
using library.Loans.Application.Interfaces;
using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;
using Moq;

namespace library.Loans.Application.Tests.CQRS.Commands;

public class ExtendLoanCommandHandlerTests
{
    private readonly Mock<ILoanRepository> _repositoryMock = new();

    [Fact]
    public async Task HandleAsync_WithValidData_ExtendsAndUpdatesLoan()
    {
        // Arrange
        var loanId = new LoanId(Guid.NewGuid());

        var loan = new Loan(
            loanId,
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            new LoanPeriod(
                new DateTime(2026, 1, 1),
                new DateTime(2026, 1, 15)));

        _repositoryMock
            .Setup(repository => repository.GetByIdAsync(loanId))
            .ReturnsAsync(loan);

        var handler = new ExtendLoanCommandHandler(
            _repositoryMock.Object);

        var command = new ExtendLoanCommand(loanId.Value, 7);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.True(result);
        Assert.Equal(new DateTime(2026, 1, 22), loan.Period.DueDate);
        Assert.Equal(1, loan.ExtensionCount);

        _repositoryMock.Verify(
            repository => repository.UpdateAsync(loan),
            Times.Once);
    }
}