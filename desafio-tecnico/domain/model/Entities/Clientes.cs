using desafio_tecnico.domain.model.Base;

namespace desafio_tecnico.domain.model.Entities;

public class Clientes : BaseEntity
{
    public Clientes()
    {
    }

    public Clientes(string name)
    {
        this.name = name;
    }

    public string name { get; set; }
    public IEnumerable<Pets> pets { get; set; } = new List<Pets>();
}