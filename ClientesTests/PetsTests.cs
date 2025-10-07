using desafio_tecnico.application.services.Clientes;
using desafio_tecnico.application.services.Clientes.Interface;
using desafio_tecnico.application.services.Pets;
using desafio_tecnico.application.services.Pets.Interfaces;
using desafio_tecnico.domain.data.repositories.Clientes.Interfaces;
using desafio_tecnico.domain.data.repositories.Pets.Interfaces;
using desafio_tecnico.domain.model.DTOs.ClientesDTO.Request;
using desafio_tecnico.domain.model.DTOs.PetsDTO.Request;
using desafio_tecnico.domain.model.Entities;
using Moq;

namespace ClientesTests;

public class PetsTests
{
    private readonly Mock<IPetsRepository> pets_repository;
    private readonly IPetsServices service;

    public PetsTests()
    {
        pets_repository = new Mock<IPetsRepository>();
        service = new PetsService(pets_repository.Object);
    }

    [Fact]
    private async Task CriacaoDePetsSucesso()
    {
        await service.SavePetsAsync(1, new PostPetsRequestDTO("josé"));
        pets_repository.Verify(c => c.SavePets(1, It.IsAny<Pets>()), Times.Once);
    }

    [Fact]
    private async Task CriacaoDePetsFalhar()
    {
        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await service.SavePetsAsync(1, new PostPetsRequestDTO("")));
        pets_repository.Verify(c => c.SavePets(1, It.IsAny<Pets>()), Times.Never);
    }
}