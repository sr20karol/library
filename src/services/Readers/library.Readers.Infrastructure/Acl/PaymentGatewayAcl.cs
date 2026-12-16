using library.Readers.Application.Ports;
using library.Readers.Infrastructure.Acl.ExternalContracts;
using library.SharedKernel.ValueObjects;

namespace library.Readers.Infrastructure.Acl;

internal sealed class PaymentGatewayAcl : IPaymentGatewayPort
{
    private readonly PaymentGatewayHttpAdapter _adapter;
    private readonly PaymentGatewayTranslator _translator;

    public PaymentGatewayAcl(
        PaymentGatewayHttpAdapter adapter,
        PaymentGatewayTranslator translator)
    {
        _adapter = adapter;
        _translator = translator;
    }

    public async Task<PaymentResult> ChargeAsync(
        Guid readerId,
        Money amount,
        string paymentToken,
        CancellationToken cancellationToken = default)
    {
        // Convert our internal request into the gateway's format.
        var request = new GatewayChargeRequestDto(
            readerId,
            (long)(amount.Amount * 100),
            amount.Currency.Code,
            paymentToken);

        // Send the request through the HTTP adapter.
        var response = await _adapter.ChargeAsync(
            request,
            cancellationToken);

        // Translate the gateway's response into our internal model.
        if (response.Error is not null)
        {
            _translator.TranslateError(response.Error);
        }

        if (response.Success is null)
        {
            throw new HttpRequestException(
                "Payment gateway returned neither success nor error.");
        }

        return _translator.TranslateSuccess(response.Success);
    }
}