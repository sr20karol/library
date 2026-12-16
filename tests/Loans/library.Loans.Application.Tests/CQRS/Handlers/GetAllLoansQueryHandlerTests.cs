using library.Loans.Application.CQRS.Queries;
using library.Loans.Application.Interfaces;
using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;
using Moq;

namespace library.Loans.Application.Tests.CQRS.Handlers;

public class GetAllLoansQueryHandlerTests
{
    private readonly Mock<ILoanRepository> _repositoryMock = new();

    [Fact]
    public async Task HandleAsync_WithExistingLoans_ReturnsLoanDtos()
    {
        // Arrange
        var loan1 = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            new LoanPeriod(
                new DateTime(2026, 1, 1),
                new DateTime(2026, 1, 15)));

        var loan2 = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            new LoanPeriod(
                new DateTime(2026, 2, 1),
                new DateTime(2026, 2, 15)));

        var loans = new List<Loan> { loan1, loan2 };

        _repositoryMock
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(loans);

        var handler = new GetAllLoansQueryHandler(
            _repositoryMock.Object);

        var query = new GetAllLoansQuery();

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(loan1.Id.Value, result[0].Id);
        Assert.Equal(loan2.Id.Value, result[1].Id);

        _repositoryMock.Verify(
            repository => repository.GetAllAsync(),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithNoLoans_ReturnsEmptyList()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(new List<Loan>());

        var handler = new GetAllLoansQueryHandler(
            _repositoryMock.Object);

        var query = new GetAllLoansQuery();

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.Empty(result);
    }
}