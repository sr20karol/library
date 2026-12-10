
using library.Loans.Domain.Entities;
using library.Loans.Domain.Enums;
using library.Loans.Domain.Exceptions;
using library.Loans.Domain.Identifiers;
using library.Loans.Domain.ValueObjects;
using library.Loans.Domain.Events;

namespace library.Loans.Domain.Tests.Entities;

public class LoanTests
{
    [Fact]
    public void Create_WithValidData_SetsStatusToActive()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        Assert.Equal(LoanStatus.Active, loan.Status);
    }

    [Fact]
    public void Create_WithEmptyId_ThrowsArgumentException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        Assert.Throws<ArgumentException>(() =>
            new Loan(
                new LoanId(Guid.Empty),
                new ReaderId(Guid.NewGuid()),
                new BookCopyId(Guid.NewGuid()),
                period));
    }

    [Fact]
    public void Create_WithValidData_StoresLoanPeriod()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        Assert.Equal(period, loan.Period);
    }

    [Fact]
    public void Create_WithNullPeriod_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Loan(
                new LoanId(Guid.NewGuid()),
                new ReaderId(Guid.NewGuid()),
                new BookCopyId(Guid.NewGuid()),
                null!));
    }

    [Fact]
    public void Create_NewLoan_HasZeroExtensions()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        Assert.Equal(0, loan.ExtensionCount);
    }

    [Fact]
    public void Extend_WithValidDays_ExtendsPeriodAndIncrementsCounter()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.Extend(7);

        Assert.Equal(new DateTime(2026, 1, 22), loan.Period.DueDate);
        Assert.Equal(1, loan.ExtensionCount);
        Assert.Equal(LoanStatus.Extended, loan.Status);
    }

    [Fact]
    public void Extend_Twice_IncrementsCounterToTwo()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.Extend(7);
        loan.Extend(7);

        Assert.Equal(2, loan.ExtensionCount);
        Assert.Equal(new DateTime(2026, 1, 29), loan.Period.DueDate);
        Assert.Equal(LoanStatus.Extended, loan.Status);
    }

    [Fact]
    public void Extend_ThirdTime_ThrowsInvalidOperationException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.Extend(7);
        loan.Extend(7);

        var exception = Assert.Throws<LoanExtensionNotAllowedException>(
            () => loan.Extend(7));

        Assert.Equal(2, exception.MaximumExtensions);
        Assert.Equal(2, exception.CurrentExtensions);
    }

    [Fact]
    public void MarkAsOverdue_WhenPastDueDate_ChangesStatusToOverdue()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.MarkAsOverdue(new DateTime(2026, 1, 16));

        Assert.Equal(LoanStatus.Overdue, loan.Status);
    }

    [Fact]
    public void MarkAsOverdue_OnDueDate_KeepsStatusActive()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.MarkAsOverdue(new DateTime(2026, 1, 15));

        Assert.Equal(LoanStatus.Active, loan.Status);
    }

    [Fact]
    public void Extend_OverdueLoan_ThrowsOverdueLoanCannotBeExtendedException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.MarkAsOverdue(new DateTime(2026, 1, 16));

        Assert.Throws<OverdueLoanCannotBeExtendedException>(
            () => loan.Extend(7));
    }

    [Fact]
    public void Return_ActiveLoan_ChangesStatusToReturned()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.Return();

        Assert.Equal(LoanStatus.Returned, loan.Status);
    }

    [Fact]
    public void Return_AlreadyReturnedLoan_ThrowsLoanAlreadyClosedException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loanId = new LoanId(Guid.NewGuid());

        var loan = new Loan(
            loanId,
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.Return();

        var exception = Assert.Throws<LoanAlreadyClosedException>(
            () => loan.Return());

        Assert.Equal(loanId, exception.LoanId);
        Assert.Equal(LoanStatus.Returned, loan.Status);
    }

    [Fact]
    public void ReportLost_ActiveLoan_ChangesStatusToLost()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.ReportLost();

        Assert.Equal(LoanStatus.Lost, loan.Status);
    }

    [Fact]
    public void ReportLost_AlreadyLostLoan_ThrowsLoanAlreadyClosedException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.ReportLost();

        var exception = Assert.Throws<LoanAlreadyClosedException>(
            () => loan.ReportLost());

        Assert.Equal(loan.Id, exception.LoanId);
        Assert.Equal(LoanStatus.Lost, loan.Status);
    }

    [Fact]
    public void Extend_ReturnedLoan_ThrowsLoanAlreadyClosedException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.Return();

        var exception = Assert.Throws<LoanAlreadyClosedException>(
            () => loan.Extend(7));

        Assert.Equal(loan.Id, exception.LoanId);
        Assert.Equal(LoanStatus.Returned, loan.Status);
        Assert.Equal(0, loan.ExtensionCount);
    }

    [Fact]
    public void Extend_LostLoan_ThrowsLoanAlreadyClosedException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.ReportLost();

        var exception = Assert.Throws<LoanAlreadyClosedException>(
            () => loan.Extend(7));

        Assert.Equal(loan.Id, exception.LoanId);
        Assert.Equal(LoanStatus.Lost, loan.Status);
        Assert.Equal(0, loan.ExtensionCount);
    }

    [Fact]
    public void Extend_WithPendingReservation_ThrowsLoanExtensionNotAllowedException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        Assert.Throws<LoanExtensionNotAllowedException>(
            () => loan.Extend(7, hasPendingReservation: true));

        Assert.Equal(0, loan.ExtensionCount);
        Assert.Equal(LoanStatus.Active, loan.Status);
        Assert.Equal(period, loan.Period);
    }

    [Fact]
    public void MarkAsOverdue_ReturnedLoan_RemainsReturned()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.Return();
        loan.MarkAsOverdue(new DateTime(2026, 1, 20));

        Assert.Equal(LoanStatus.Returned, loan.Status);
    }

    [Fact]
    public void MarkAsOverdue_LostLoan_RemainsLost()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.ReportLost();
        loan.MarkAsOverdue(new DateTime(2026, 1, 20));

        Assert.Equal(LoanStatus.Lost, loan.Status);
    }

    [Fact]
    public void Extend_ExceedingMaximumLoanPeriod_ThrowsArgumentException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 4, 1));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        Assert.Throws<ArgumentException>(() => loan.Extend(30));

        Assert.Equal(period, loan.Period);
        Assert.Equal(0, loan.ExtensionCount);
        Assert.Equal(LoanStatus.Active, loan.Status);
    }

    [Fact]
    public void Return_LostLoan_ThrowsLoanAlreadyClosedException()
    {
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.ReportLost();

        var exception = Assert.Throws<LoanAlreadyClosedException>(
            () => loan.Return());

        Assert.Equal(loan.Id, exception.LoanId);
        Assert.Equal(LoanStatus.Lost, loan.Status);
    }

    [Fact]
    public void Create_WithReaderAndBookCopy_StoresTheirIds()
    {
        var loanId = new LoanId(Guid.NewGuid());
        var readerId = new ReaderId(Guid.NewGuid());
        var bookCopyId = new BookCopyId(Guid.NewGuid());

        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(loanId, readerId, bookCopyId, period);

        Assert.Equal(readerId, loan.ReaderId);
        Assert.Equal(bookCopyId, loan.BookCopyId);
    }

    [Fact]
    public void Create_WithEmptyReaderId_ThrowsArgumentException()
    {
        // Arrange
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Loan(
                new LoanId(Guid.NewGuid()),
                new ReaderId(Guid.Empty),
                new BookCopyId(Guid.NewGuid()),
                period));
    }

    [Fact]
    public void Create_WithEmptyBookCopyId_ThrowsArgumentException()
    {
        // Arrange
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Loan(
                new LoanId(Guid.NewGuid()),
                new ReaderId(Guid.NewGuid()),
                new BookCopyId(Guid.Empty),
                period));
    }

    [Fact]
    public void Create_WithValidData_RecordsLoanIssuedEvent()
    {
        // Arrange
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        // Act
        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        // Assert
        Assert.Contains(loan.DomainEvents, e => e is LoanIssued);
    }

    [Fact]
    public void Extend_WithValidDays_RecordsLoanExtendedEvent()
    {
        // Arrange
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        // Act
        loan.Extend(7);

        // Assert
        Assert.Contains(loan.DomainEvents, e => e is LoanExtended);
    }

    [Fact]
    public void Extend_WithPendingReservation_DoesNotRecordLoanExtendedEvent()
    {
        // Arrange
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        var initialEventCount = loan.DomainEvents.Count;

        // Act
        Assert.Throws<LoanExtensionNotAllowedException>(
            () => loan.Extend(7, hasPendingReservation: true));

        // Assert
        Assert.Equal(initialEventCount, loan.DomainEvents.Count);
    }

    [Fact]
    public void ClearDomainEvents_RemovesAllRecordedEvents()
    {
        // Arrange
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        var loan = new Loan(
            new LoanId(Guid.NewGuid()),
            new ReaderId(Guid.NewGuid()),
            new BookCopyId(Guid.NewGuid()),
            period);

        loan.Extend(7);

        // Act
        loan.ClearDomainEvents();

        // Assert
        Assert.Empty(loan.DomainEvents);
    }
}
