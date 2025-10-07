using desafio_tecnico.domain.model.ENUM;

namespace desafio_tecnico.domain.data.repositories.Agendamentos.Interfaces;

public interface IAgendamentosRepository
{
    ValueTask CreateAgendamentoAsync(model.Entities.Agendamentos entity);
    ValueTask<List<model.Entities.Agendamentos>> ListaAgendamentosAsync();
    Task AlterarStatusDoAgendamento(long id, StatusAgendamento novo_status);
    public ValueTask<bool> IsExists(long id);
}