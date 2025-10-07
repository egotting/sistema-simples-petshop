using desafio_tecnico.application.services.Agendamentos;
using desafio_tecnico.application.services.Agendamentos.Interface;
using desafio_tecnico.application.services.Clientes;
using desafio_tecnico.application.services.Clientes.Interface;
using desafio_tecnico.domain.data.repositories.Agendamentos.Interfaces;
using desafio_tecnico.domain.data.repositories.Clientes.Interfaces;
using desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Request;
using desafio_tecnico.domain.model.DTOs.ClientesDTO.Request;
using desafio_tecnico.domain.model.Entities;
using desafio_tecnico.domain.model.ENUM;
using Moq;

namespace ClientesTests;

public class AgendamentosTets
{
    private readonly Mock<IAgendamentosRepository> repository;
    private readonly IAgendamentosService service;

    public AgendamentosTets()
    {
        repository = new Mock<IAgendamentosRepository>();
        service = new AgendamentosService(repository.Object);
    }

    [Fact]
    private async Task CriacaoDeClienteSucesso()
    {
        var response = new PostAgendamentoRequestDTO(1, "banho", DateTimeOffset.MaxValue);
        await service.CreateAgendamentoAsync(response);
        repository.Verify(c => c.CreateAgendamentoAsync(It.IsAny<Agendamentos>()), Times.Once);
    }

    [Fact]
    private async Task AlterarStatusDoAgendamento()
    {
        await service.AlterarStatusDoAgendamento(1, StatusAgendamento.CANCELADO);
        repository.Verify(c => c.AlterarStatusDoAgendamento(1, It.IsAny<StatusAgendamento>()), Times.Once);
    }

    [Fact]
    private async Task AlterarStatusDoAgendamentoFalha()
    {
        await service.AlterarStatusDoAgendamento(1, StatusAgendamento.CANCELADO);
        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await service.AlterarStatusDoAgendamento(0, StatusAgendamento.AGENDADO));
        repository.Verify(c => c.AlterarStatusDoAgendamento(1, It.IsAny<StatusAgendamento>()), Times.Never);
    }
}