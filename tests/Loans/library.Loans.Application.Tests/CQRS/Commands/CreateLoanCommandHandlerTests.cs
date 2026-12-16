using library.Loans.Application.CQRS.Commands;
using library.Loans.Application.Interfaces;
using library.Loans.Domain.Entities;
using Moq;

namespace library.Loans.Application.Tests.CQRS.Commands;

public class CreateLoanCommandHandlerTests
{
    private readonly Mock<ILoanRepository> _repositoryMock = new();

    [Fact]
    public async Task HandleAsync_WithValidData_CreatesAndSavesLoan()
    {
        // Arrange
        var handler = new CreateLoanCommandHandler(
            _repositoryMock.Object);

        var readerId = Guid.NewGuid();
        var bookCopyId = Guid.NewGuid();

        var command = new CreateLoanCommand(
            readerId,
            bookCopyId,
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(readerId, result.ReaderId);
        Assert.Equal(bookCopyId, result.BookCopyId);
        Assert.Equal(new DateTime(2026, 1, 15), result.DueDate);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<Loan>(loan =>
                    loan.ReaderId.Value == readerId &&
                    loan.BookCopyId.Value == bookCopyId)),
            Times.Once);
    }
}