using desafio_tecnico.domain.model.DTOs.PetsDTO.Response;
using desafio_tecnico.domain.model.Entities;

namespace desafio_tecnico.domain.model.DTOs.ClientesDTO.Response;

public record GetClienteResponseDTO(
    long clientId,
    string name,
    IEnumerable<GetPetsResponseDTO> pets
);