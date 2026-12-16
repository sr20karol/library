using library.Readers.Application.Ports;
using library.Readers.Domain.Exceptions;
using library.Readers.Infrastructure;
using library.Readers.Infrastructure.Acl;
using library.SharedKernel.ValueObjects;
using System.Net;
using System.Text;

namespace library.Readers.Infrastructure.Tests.Acl;

public class PaymentGatewayAclTests
{
    [Fact]
    public async Task ChargeAsync_WhenGatewaySucceeds_ReturnsPaymentResult()
    {
        // Arrange
        var responseJson = """
        {
            "status": "SUCCEEDED",
            "amountInMinorUnits": 2500,
            "currencyCode": "PLN",
            "transactionReference": "TX-123"
        }
        """;

        var handler = new FakeHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    responseJson,
                    Encoding.UTF8,
                    "application/json")
            });

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://fake-gateway.test/")
        };

        var adapter = new PaymentGatewayHttpAdapter(httpClient);
        var translator = new PaymentGatewayTranslator();

        var acl = new PaymentGatewayAcl(adapter, translator);

        var amount = new Money(25m, new Currency("PLN"));

        // Act
        var result = await acl.ChargeAsync(
            Guid.NewGuid(),
            amount,
            "test-token");

        // Assert
        Assert.True(result.IsSucceeded);
        Assert.Equal(25m, result.Amount.Amount);
        Assert.Equal("PLN", result.Amount.Currency.Code);
        Assert.Equal("TX-123", result.TransactionReference);
    }

    [Fact]
    public async Task ChargeAsync_WhenGatewayDeclines_ThrowsPaymentRejectedException()
    {
        // Arrange
        var responseJson = """
        {
            "errorCode": "DECLINED",
            "message": "Payment was declined."
        }
        """;

        var handler = new FakeHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(
                    responseJson,
                    Encoding.UTF8,
                    "application/json")
            });

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://fake-gateway.test/")
        };

        var adapter = new PaymentGatewayHttpAdapter(httpClient);
        var translator = new PaymentGatewayTranslator();

        var acl = new PaymentGatewayAcl(adapter, translator);

        var amount = new Money(25m, new Currency("PLN"));

        // Act & Assert
        await Assert.ThrowsAsync<PaymentRejectedException>(
            () => acl.ChargeAsync(
                Guid.NewGuid(),
                amount,
                "test-token"));
    }
}

internal sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpResponseMessage _response;

    public FakeHttpMessageHandler(HttpResponseMessage response)
    {
        _response = response;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(_response);
    }
}