using desafio_tecnico.application.services.Agendamentos;
using desafio_tecnico.application.services.Agendamentos.Interface;
using desafio_tecnico.application.services.Clientes;
using desafio_tecnico.application.services.Clientes.Interface;
using desafio_tecnico.application.services.Pets;
using desafio_tecnico.application.services.Pets.Interfaces;
using desafio_tecnico.domain.data.repositories.Agendamentos;
using desafio_tecnico.domain.data.repositories.Agendamentos.Interfaces;
using desafio_tecnico.domain.data.repositories.Clientes;
using desafio_tecnico.domain.data.repositories.Clientes.Interfaces;
using desafio_tecnico.domain.data.repositories.Pets;
using desafio_tecnico.domain.data.repositories.Pets.Interfaces;

namespace desafio_tecnico.IoC;

public static class DependencyInjectionRegister
{
    public static IServiceCollection InjectRepositories
    (
        this IServiceCollection services
    )
    {
        services.AddScoped<IClientesRepository, ClientesRepository>();
        services.AddScoped<IPetsRepository, PetsRepository>();
        services.AddScoped<IAgendamentosRepository, AgendamentosRepository>();
        return services;
    }

    public static IServiceCollection InjectService(
        this IServiceCollection services)
    {
        services.AddScoped<IClientesService, ClientesService>();
        services.AddScoped<IAgendamentosService, AgendamentosService>();
        services.AddScoped<IPetsServices, PetsService>();
        return services;
    }
}