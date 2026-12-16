using library.Readers.Infrastructure.Acl;
using library.Readers.Infrastructure.Acl.ExternalContracts;
using System.Net;

namespace library.Readers.Infrastructure.Tests.Acl;

public class PaymentGatewayHttpAdapterTests
{
    [Fact]
    public async Task ChargeAsync_WhenResponseBodyIsNull_ThrowsHttpRequestException()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("null")
            });

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://fake-gateway.test/")
        };

        var adapter = new PaymentGatewayHttpAdapter(httpClient);

        var request = new GatewayChargeRequestDto(
            Guid.NewGuid(),
            2500,
            "PLN",
            "test-token");

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(
            () => adapter.ChargeAsync(request));
    }
}