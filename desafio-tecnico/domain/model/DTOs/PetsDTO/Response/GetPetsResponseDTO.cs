using desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Response;
using desafio_tecnico.domain.model.Entities;

namespace desafio_tecnico.domain.model.DTOs.PetsDTO.Response;

public record GetPetsResponseDTO(
    long petId,
    string nome,
    IEnumerable<GetAgendamentosResponseDTO> agendamentos
);