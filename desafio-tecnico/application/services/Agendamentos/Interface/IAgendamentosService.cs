using desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Request;
using desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Response;
using desafio_tecnico.domain.model.ENUM;

namespace desafio_tecnico.application.services.Agendamentos.Interface;

public interface IAgendamentosService
{
    Task CreateAgendamentoAsync(PostAgendamentoRequestDTO entity);
    ValueTask<List<GetAgendamentosResponseDTO>> ListaAgendamentosAsync();
    Task AlterarStatusDoAgendamento(long id, StatusAgendamento novo_status);
}