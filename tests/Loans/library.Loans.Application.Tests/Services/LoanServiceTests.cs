using library.Loans.Application.Interfaces;
using library.Loans.Application.Services;
using library.Loans.Domain.Entities;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;
using Moq;

namespace library.Loans.Application.Tests.Services;

public class LoanServiceTests
{
    private readonly Mock<ILoanRepository> _repositoryMock = new();

    [Fact]
    public async Task CreateLoanAsync_WithValidData_SavesLoan()
    {
        // Arrange
        var service = new LoanService(_repositoryMock.Object);

        var readerId = new ReaderId(Guid.NewGuid());
        var bookCopyId = new BookCopyId(Guid.NewGuid());

        var startDate = new DateTime(2026, 1, 1);
        var dueDate = new DateTime(2026, 1, 15);

        // Act
        var result = await service.CreateLoanAsync(
            readerId,
            bookCopyId,
            startDate,
            dueDate);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(readerId.Value, result.ReaderId);
        Assert.Equal(bookCopyId.Value, result.BookCopyId);

        _repositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<Loan>(loan =>
                    loan.ReaderId == readerId &&
                    loan.BookCopyId == bookCopyId)),
            Times.Once);
    }

    [Fact]
    public async Task ExtendLoanAsync_WithValidData_ExtendsAndUpdatesLoan()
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

        var service = new LoanService(_repositoryMock.Object);

        // Act
        await service.ExtendLoanAsync(loanId, 7);

        // Assert
        Assert.Equal(new DateTime(2026, 1, 22), loan.Period.DueDate);
        Assert.Equal(1, loan.ExtensionCount);

        _repositoryMock.Verify(
            repository => repository.UpdateAsync(loan),
            Times.Once);
    }

    [Fact]
    public async Task ReturnLoanAsync_WithValidData_ReturnsAndUpdatesLoan()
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

        var service = new LoanService(_repositoryMock.Object);

        // Act
        await service.ReturnLoanAsync(loanId);

        // Assert
        Assert.Equal(
            library.Loans.Domain.Enums.LoanStatus.Returned,
            loan.Status);

        _repositoryMock.Verify(
            repository => repository.UpdateAsync(loan),
            Times.Once);
    }

    [Fact]
    public async Task GetLoanByIdAsync_WithExistingLoan_ReturnsLoanDto()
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
            .Setup(repository => repository.GetByIdAsync(loanId))
            .ReturnsAsync(loan);

        var service = new LoanService(_repositoryMock.Object);

        // Act
        var result = await service.GetLoanByIdAsync(loanId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(loanId.Value, result.Id);
        Assert.Equal(readerId.Value, result.ReaderId);
        Assert.Equal(bookCopyId.Value, result.BookCopyId);
        Assert.Equal(new DateTime(2026, 1, 15), result.DueDate);
    }
}