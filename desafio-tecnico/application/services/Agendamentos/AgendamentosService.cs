using desafio_tecnico.application.services.Agendamentos.Interface;
using desafio_tecnico.domain.data.repositories.Agendamentos.Interfaces;
using desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Request;
using desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Response;
using desafio_tecnico.domain.model.ENUM;

namespace desafio_tecnico.application.services.Agendamentos;

public class AgendamentosService(IAgendamentosRepository repository) : IAgendamentosService
{
    public async Task CreateAgendamentoAsync(PostAgendamentoRequestDTO entity)
    {
        if (entity.data_agendada <= DateTimeOffset.UtcNow)
        {
            throw new ArgumentException("Só pode marcar para datas futuras");
        }

        if (string.IsNullOrEmpty(entity.agendamento_para))
            throw new ArgumentException("O`que quer fazer no seu pet?");
        var response =
            new domain.model.Entities.Agendamentos(entity.petId, entity.agendamento_para, entity.data_agendada);
        await repository.CreateAgendamentoAsync(response);
    }

    public async ValueTask<List<GetAgendamentosResponseDTO>> ListaAgendamentosAsync()
    {
        var response = await repository.ListaAgendamentosAsync();
        return response.Select(a => new GetAgendamentosResponseDTO(
            a.id,
            a.pet.nome,
            a.status.ToString(),
            a.agendamento_para,
            a.data_agendada
        )).ToList();
    }

    public async Task AlterarStatusDoAgendamento(long id, StatusAgendamento novo_status)
    {
        await repository.AlterarStatusDoAgendamento(id, novo_status);
    }
}