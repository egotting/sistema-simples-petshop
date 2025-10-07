using desafio_tecnico.domain.model.Base;

namespace desafio_tecnico.domain.model.Entities;

public class Pets : BaseEntity
{
    public Pets()
    {
    }

    public Pets(string nome)
    {
        this.nome = nome;
    }

    public string nome { get; set; }
    public long donoId { get; set; }
    public Clientes dono { get; set; }
    public IEnumerable<Agendamentos>? agendamentos { get; set; } = new List<Agendamentos>();
}