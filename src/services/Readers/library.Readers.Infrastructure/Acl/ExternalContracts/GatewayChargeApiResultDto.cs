namespace library.Readers.Infrastructure.Acl.ExternalContracts;

public sealed record GatewayChargeApiResultDto(
    GatewayChargeResponseDto? Success,
    GatewayErrorDto? Error);