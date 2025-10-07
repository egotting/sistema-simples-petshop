using desafio_tecnico.application.services.Pets.Interfaces;
using desafio_tecnico.domain.data.repositories.Clientes.Interfaces;
using desafio_tecnico.domain.data.repositories.Pets.Interfaces;
using desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Response;
using desafio_tecnico.domain.model.DTOs.PetsDTO.Request;
using desafio_tecnico.domain.model.DTOs.PetsDTO.Response;
using desafio_tecnico.domain.model.Entities;

namespace desafio_tecnico.application.services.Pets;

public class PetsService(IPetsRepository repository)
    : IPetsServices
{
    public async Task SavePetsAsync(long clientId, PostPetsRequestDTO request)
    {
        if (string.IsNullOrEmpty(request.nome))
            throw new ArgumentException("O Precisa por o nome do pet!");
        var response = new domain.model.Entities.Pets(request.nome);
        await repository.SavePets(clientId, response);
    }

    public async Task<List<GetPetsResponseDTO>> GetListaPetsDoClienteAsync(long id)
    {
        var response = await repository.GetAllPets(id);

        return response.Select(p => new GetPetsResponseDTO(
            p.id,
            p.nome,
            p.agendamentos.Select(a => new GetAgendamentosResponseDTO(
                a.petId,
                a.pet.nome,
                a.status.ToString(),
                a.agendamento_para,
                a.data_agendada
            )).ToList()
        )).ToList();
    }
}