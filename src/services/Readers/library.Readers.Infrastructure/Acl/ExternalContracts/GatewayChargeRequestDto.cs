namespace library.Readers.Infrastructure.Acl.ExternalContracts;

public sealed record GatewayChargeRequestDto(
    Guid ReaderId,
    long AmountInMinorUnits,
    string CurrencyCode,
    string PaymentToken);
