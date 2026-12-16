using Microsoft.Extensions.DependencyInjection;
using library.Readers.Application.Ports;
using library.Readers.Infrastructure.Acl;

namespace library.Readers.Infrastructure.DependencyInjection;

public static class ReadersInfrastructureExtensions
{
    public static IServiceCollection AddReadersInfrastructure(
        this IServiceCollection services,
        string gatewayBaseAddress)
    {
        services.AddTransient<PaymentGatewayTranslator>();

        services.AddHttpClient<PaymentGatewayHttpAdapter>(client =>
        {
            client.BaseAddress = new Uri(gatewayBaseAddress);
        });

        services.AddTransient<IPaymentGatewayPort, PaymentGatewayAcl>();

        return services;
    }
}