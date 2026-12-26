using Fleet.Application.Common;
using Fleet.Domain.Enums;
using Xunit;

namespace Fleet.UnitTests.Common;

public class DocumentExpiryCalculatorTests
{
    [Fact]
    public void CalculateDaysRemaining_ShouldReturnPositiveNumber()
    {
        // Arrange
        var today = new DateOnly(2026, 12, 26);
        var expiryDate = new DateOnly(2027, 1, 10);

        // Act
        var result = DocumentExpiryCalculator.CalculateDaysRemaining(expiryDate, today);

        // Assert
        Assert.Equal(15, result);
    }

    [Fact]
    public void CalculateDaysRemaining_ShouldReturnNegativeNumber()
    {
        // Arrange
        var today = new DateOnly(2026, 12, 26);
        var expiryDate = new DateOnly(2026, 12, 20);

        // Act
        var result = DocumentExpiryCalculator.CalculateDaysRemaining(expiryDate, today);

        // Assert
        Assert.Equal(-6, result);
    }

    [Fact]
    public void CalculateDaysRemaining_ShouldReturnZero()
    {
        // Arrange
        var today = new DateOnly(2026, 12, 26);

        // Act
        var result = DocumentExpiryCalculator
            .CalculateDaysRemaining(today, today);

        // Assert
        Assert.Equal(0, result);
    }

    [Theory]
    [InlineData(-1, DocumentExpiryStatus.Expired)]
    [InlineData(-30, DocumentExpiryStatus.Expired)]
    [InlineData(0, DocumentExpiryStatus.Critical)]
    [InlineData(7, DocumentExpiryStatus.Critical)]
    [InlineData(8, DocumentExpiryStatus.Warning)]
    [InlineData(15, DocumentExpiryStatus.Warning)]
    [InlineData(16, DocumentExpiryStatus.ExpiringSoon)]
    [InlineData(30, DocumentExpiryStatus.ExpiringSoon)]
    [InlineData(31, DocumentExpiryStatus.Valid)]
    [InlineData(100, DocumentExpiryStatus.Valid)]
    public void GetStatus_ShouldReturnCorrectStatus(int daysRemaining, DocumentExpiryStatus expectedStatus)
    {
        // Act
        var result = DocumentExpiryCalculator.GetStatus(daysRemaining);

        // Assert
        Assert.Equal(expectedStatus, result);
    }
}