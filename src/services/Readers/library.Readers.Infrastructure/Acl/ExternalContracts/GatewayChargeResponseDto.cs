namespace library.Readers.Infrastructure.Acl.ExternalContracts;

public sealed record GatewayChargeResponseDto(
    string Status,
    long AmountInMinorUnits,
    string CurrencyCode,
    string TransactionReference);
