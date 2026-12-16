using System.Net.Http.Json;
using library.Readers.Infrastructure.Acl.ExternalContracts;

namespace library.Readers.Infrastructure.Acl;

internal sealed class PaymentGatewayHttpAdapter
{
    private readonly HttpClient _httpClient;

    public PaymentGatewayHttpAdapter(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<GatewayChargeApiResultDto> ChargeAsync(
        GatewayChargeRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "charges",
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content
                .ReadFromJsonAsync<GatewayErrorDto>(
                    cancellationToken: cancellationToken);

            if (error is null)
                throw new HttpRequestException(
                    "Invalid payment gateway error response.");

            return new GatewayChargeApiResultDto(null, error);
        }

        var success = await response.Content
            .ReadFromJsonAsync<GatewayChargeResponseDto>(
                cancellationToken: cancellationToken);

        if (success is null)
            throw new HttpRequestException(
                "Invalid payment gateway response.");

        return new GatewayChargeApiResultDto(success, null);
    }
}