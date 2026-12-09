
using library.Loans.Domain.ValueObjects;
using Xunit;

namespace library.Loans.Domain.Tests.ValueObjects;

public class LoanPeriodTests
{
    [Fact]
    public void Constructor_WithValidDates_CreatesLoanPeriod()
    {
        // Arrange
        var startDate = new DateTime(2026, 1, 1);
        var dueDate = new DateTime(2026, 1, 15);

        // Act
        var period = new LoanPeriod(startDate, dueDate);

        // Assert
        Assert.Equal(startDate, period.StartDate);
        Assert.Equal(dueDate, period.DueDate);
    }


    [Fact]
    public void Constructor_WithDueDateBeforeStartDate_ThrowsArgumentException()
    {
        // Arrange
        var startDate = new DateTime(2026, 1, 15);
        var dueDate = new DateTime(2026, 1, 1);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new LoanPeriod(startDate, dueDate));
    }

    [Fact]
    public void Constructor_WithPeriodLongerThan90Days_ThrowsArgumentException()
    {
        // Arrange
        var startDate = new DateTime(2026, 1, 1);
        var dueDate = startDate.AddDays(91);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new LoanPeriod(startDate, dueDate));
    }

    [Fact]
    public void ExtendByDays_WithValidDays_ReturnsNewLoanPeriod()
    {
        // Arrange
        var startDate = new DateTime(2026, 1, 1);
        var dueDate = new DateTime(2026, 1, 15);
        var period = new LoanPeriod(startDate, dueDate);

        // Act
        var extendedPeriod = period.ExtendByDays(7);

        // Assert
        Assert.Equal(startDate, extendedPeriod.StartDate);
        Assert.Equal(new DateTime(2026, 1, 22), extendedPeriod.DueDate);

        // Original object remains unchanged
        Assert.Equal(dueDate, period.DueDate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void ExtendByDays_WithInvalidDays_ThrowsArgumentOutOfRangeException(int days)
    {
        // Arrange
        var period = new LoanPeriod(
            new DateTime(2026, 1, 1),
            new DateTime(2026, 1, 15));

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            period.ExtendByDays(days));
    }



}
