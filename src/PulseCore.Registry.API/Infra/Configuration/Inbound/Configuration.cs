using Domain.Ports.Inbound;
using Domain.Ports.UseCases;

namespace Infra.Configuration.Inbound;

public static class InboundConfiguration
{
    public static IServiceCollection AddInboundConfiguration(this IServiceCollection services)
    {
        services.AddScoped<IRegistrarPacienteUseCase, RegistrarPacienteUseCase>();

        return services;
    }
}