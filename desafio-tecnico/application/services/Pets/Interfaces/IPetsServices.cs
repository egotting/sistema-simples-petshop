using desafio_tecnico.domain.model.DTOs.PetsDTO.Request;
using desafio_tecnico.domain.model.DTOs.PetsDTO.Response;

namespace desafio_tecnico.application.services.Pets.Interfaces;

public interface IPetsServices
{
    Task SavePetsAsync(long id, PostPetsRequestDTO request);
    Task<List<GetPetsResponseDTO>> GetListaPetsDoClienteAsync(long donoId);
}