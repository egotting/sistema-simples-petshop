using desafio_tecnico.domain.data.repositories.Agendamentos.Interfaces;
using desafio_tecnico.domain.model.Base;
using desafio_tecnico.domain.model.ENUM;
using desafio_tecnico.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_tecnico.domain.data.repositories.Agendamentos;

public class AgendamentosRepository : IAgendamentosRepository
{
    protected Context context { get; }
    protected DbSet<model.Entities.Agendamentos> dbset { get; }

    public AgendamentosRepository(Context context)
    {
        this.context = context;
        this.dbset = context.Set<model.Entities.Agendamentos>();
    }


    public async ValueTask CreateAgendamentoAsync(model.Entities.Agendamentos entity)
    {

        var pet = await context.Pets.AnyAsync();
        if (!pet)
        {
            throw new ArgumentException("Pet não existe");
        }


        dbset.Entry(entity).State = EntityState.Added;
        entity.inserido = DateTime.UtcNow;
        await dbset.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async ValueTask<List<model.Entities.Agendamentos>> ListaAgendamentosAsync()
        => await dbset
            .Include(p => p.pet)
            .AsNoTrackingWithIdentityResolution()
            .ToListAsync();

    public async Task AlterarStatusDoAgendamento(long id, StatusAgendamento novo_status)
    {
        if (!await IsExists(id))
            throw new ArgumentException("Agendamento não existe");

        var agendamento = await dbset.FindAsync(id);
        dbset.Entry(agendamento).State = EntityState.Modified;
        agendamento.atualizado = DateTime.UtcNow;
        agendamento.status = novo_status;
        agendamento.data_agendada = DateTimeOffset.MinValue;
        agendamento.agendamento_para = "";
        dbset.Update(agendamento);
        await context.SaveChangesAsync();
    }

    public async ValueTask<bool> IsExists(long id)
        => await dbset.AnyAsync(e => e.id == id);
}