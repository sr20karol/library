
using library.Readers.Domain.Exceptions;
using library.Readers.Infrastructure.Acl.ExternalContracts;
using library.SharedKernel.ValueObjects;
using Xunit;
using library.Readers.Infrastructure.Acl;

namespace library.Readers.Infrastructure.Tests.Translators;

public sealed class PaymentGatewayTranslatorTests
{
    private readonly PaymentGatewayTranslator _translator = new();

    [Fact]
    public void TranslateSuccess_ConvertsMinorUnitsIntoMoney()
    {
        // Arrange
        var response = new GatewayChargeResponseDto(
            "SUCCEEDED",
            2500,
            "PLN",
            "TX-12345");

        // Act
        var result = _translator.TranslateSuccess(response);

        // Assert
        Assert.Equal(25.00m, result.Amount.Amount);
    }

    [Fact]
    public void TranslateSuccess_PreservesCurrencyCode()
    {
        // Arrange
        var response = new GatewayChargeResponseDto(
            "SUCCEEDED",
            2500,
            "PLN",
            "TX-12345");

        // Act
        var result = _translator.TranslateSuccess(response);

        // Assert
        Assert.Equal(new Currency("PLN"), result.Amount.Currency);
    }

    [Fact]
    public void TranslateSuccess_PreservesTransactionReference()
    {
        // Arrange
        var response = new GatewayChargeResponseDto(
            "SUCCEEDED",
            2500,
            "PLN",
            "TX-12345");

        // Act
        var result = _translator.TranslateSuccess(response);

        // Assert
        Assert.Equal("TX-12345", result.TransactionReference);
        Assert.True(result.IsSucceeded);
    }

    [Fact]
    public void TranslateError_DeclinedPayment_ThrowsPaymentRejectedException()
    {
        // Arrange
        var error = new GatewayErrorDto(
            "DECLINED",
            "Payment was declined.");

        // Act
        var exception = Assert.Throws<PaymentRejectedException>(
            () => _translator.TranslateError(error));

        // Assert
        Assert.Equal("Payment was declined.", exception.Message);
    }

    [Fact]
    public void TranslateError_UnknownErrorCode_ThrowsInvalidOperationException()
    {
        // Arrange
        var error = new GatewayErrorDto(
            "UNKNOWN_ERROR",
            "Unexpected gateway error.");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => _translator.TranslateError(error));
    }
}
