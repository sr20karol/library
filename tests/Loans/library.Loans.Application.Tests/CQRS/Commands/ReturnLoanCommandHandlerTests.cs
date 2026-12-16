using library.Loans.Application.CQRS.Commands;
using library.Loans.Application.Interfaces;
using library.Loans.Domain.Entities;
using library.Loans.Domain.Enums;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;
using Moq;

namespace library.Loans.Application.Tests.CQRS.Commands;

public class ReturnLoanCommandHandlerTests
{
    private readonly Mock<ILoanRepository> _repositoryMock = new();

    [Fact]
    public async Task HandleAsync_WithValidData_ReturnsAndUpdatesLoan()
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

        var handler = new ReturnLoanCommandHandler(
            _repositoryMock.Object);

        var command = new ReturnLoanCommand(loanId.Value);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.True(result);
        Assert.Equal(LoanStatus.Returned, loan.Status);

        _repositoryMock.Verify(
            repository => repository.UpdateAsync(loan),
            Times.Once);
    }
}