
using library.SharedKernel.ValueObjects;

namespace library.Readers.Application.Ports;

public interface IPaymentGatewayPort
{
    Task<PaymentResult> ChargeAsync(
        Guid readerId,
        Money amount,
        string paymentToken,
        CancellationToken cancellationToken = default);
}

public sealed record PaymentResult(
    bool IsSucceeded,
    Money Amount,
    string TransactionReference,
    string? FailureReason = null);
