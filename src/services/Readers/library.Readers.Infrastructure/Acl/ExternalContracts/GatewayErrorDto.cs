namespace library.Readers.Infrastructure.Acl.ExternalContracts;

public sealed record GatewayErrorDto(
    string ErrorCode,
    string Message);
