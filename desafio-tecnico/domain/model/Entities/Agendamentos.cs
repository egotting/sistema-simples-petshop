using desafio_tecnico.domain.model.Base;
using desafio_tecnico.domain.model.ENUM;

namespace desafio_tecnico.domain.model.Entities;

public class Agendamentos : BaseEntity
{
    public Agendamentos()
    {
    }

    public Agendamentos(long petId, string? agendamento_para, DateTimeOffset? data_agendada)
    {
        this.petId = petId;
        this.agendamento_para = agendamento_para;
        this.data_agendada = data_agendada;
    }

    public long petId { get; set; }
    public Pets pet { get; set; }
    public string? agendamento_para { get; set; }
    public StatusAgendamento status { get; set; } = StatusAgendamento.AGENDADO;
    public DateTimeOffset? data_agendada { get; set; }
}