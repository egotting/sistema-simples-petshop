using desafio_tecnico.application.services.Clientes;
using desafio_tecnico.application.services.Clientes.Interface;
using desafio_tecnico.domain.data.repositories.Clientes.Interfaces;
using desafio_tecnico.domain.model.DTOs.ClientesDTO.Request;
using desafio_tecnico.domain.model.Entities;
using Moq;

namespace ClientesTests;

public class ClienteTests
{
    private readonly Mock<IClientesRepository> repository;
    private readonly IClientesService service;

    public ClienteTests()
    {
        repository = new Mock<IClientesRepository>();
        service = new ClientesService(repository.Object);
    }

    [Fact]
    private async Task CriacaoDeClienteSucesso()
    {
        var response = new PostClienteRequestDTO("josé");
        await service.SaveAsync(response);
        repository.Verify(c => c.SaveAsync(It.IsAny<Clientes>()), Times.Once);
    }

    [Fact]
    private async Task CriacaoDeClienteFalhar()
    {
        var response = new PostClienteRequestDTO("");
        await Assert.ThrowsAsync<ArgumentException>(async () => await service.SaveAsync(response));
        repository.Verify(c => c.SaveAsync(It.IsAny<Clientes>()), Times.Never);
    }
}