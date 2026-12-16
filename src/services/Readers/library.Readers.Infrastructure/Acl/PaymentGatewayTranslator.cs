using library.Readers.Application.Ports;
using library.Readers.Domain.Exceptions;
using library.Readers.Infrastructure.Acl.ExternalContracts;
using library.SharedKernel.ValueObjects;

namespace library.Readers.Infrastructure.Acl;

internal sealed class PaymentGatewayTranslator
{
    public PaymentResult TranslateSuccess(
        GatewayChargeResponseDto response)
    {
        if (!string.Equals(
                response.Status,
                "SUCCEEDED",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Unexpected payment status: {response.Status}");
        }

        // Gateway uses minor units (2500 = 25.00 PLN).
        decimal amount = response.AmountInMinorUnits / 100m;

        var money = new Money(
            amount,
            new Currency(response.CurrencyCode));

        return new PaymentResult(
            true,
            money,
            response.TransactionReference);
    }

    public void TranslateError(GatewayErrorDto error)
    {
        if (string.Equals(
                error.ErrorCode,
                "DECLINED",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new PaymentRejectedException(error.Message);
        }

        throw new InvalidOperationException(
            $"Unexpected payment gateway error: {error.ErrorCode}");
    }
}
