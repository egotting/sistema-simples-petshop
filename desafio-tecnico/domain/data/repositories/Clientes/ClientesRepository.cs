using desafio_tecnico.domain.data.repositories.Clientes.Interfaces;
using desafio_tecnico.Models;
using Microsoft.EntityFrameworkCore;

namespace desafio_tecnico.domain.data.repositories.Clientes;

public class ClientesRepository : IClientesRepository
{
    protected Context context { get; }
    protected DbSet<model.Entities.Clientes> dbset { get; }

    public ClientesRepository(Context context)
    {
        this.context = context;
        this.dbset = context.Set<model.Entities.Clientes>();
    }

    public async ValueTask SaveAsync(model.Entities.Clientes entity)
    {
        if (await IsExists(entity.id))
        {
            throw new ArgumentException("Usuario já existe");
        }

        dbset.Entry(entity).State = EntityState.Added;
        entity.inserido = DateTime.UtcNow;
        await dbset.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(long id, model.Entities.Clientes entity)
    {
        if (string.IsNullOrEmpty(entity.name))
            throw new ArgumentException("Não pode ser vazio");
        var cliente = await GetByIdAsync(id);
        context.Entry(cliente).State = EntityState.Modified;
        cliente.name = entity.name;
        cliente.atualizado = DateTime.UtcNow;
        await context.SaveChangesAsync();
    }


    public async ValueTask<model.Entities.Clientes> GetByIdAsync(long id)
        => await dbset.AsNoTrackingWithIdentityResolution()
            .Include(p => p.pets)
            .ThenInclude(a => a.agendamentos)
            .FirstOrDefaultAsync(e => e.id == id) ?? throw new ArgumentException("Cliente não existe");

    public async ValueTask<List<model.Entities.Clientes>> GetAll()
        => await dbset.AsNoTrackingWithIdentityResolution()
            .Include(p => p.pets)
            .ThenInclude(a => a.agendamentos)
            .ToListAsync();

    public async Task DeleteAsync(long id)
    {
        var entity = await GetByIdAsync(id);
        dbset.Remove(entity);
        await context.SaveChangesAsync();
    }

    public async Task<bool> IsExists(long id)
        => await dbset.AnyAsync(e => e.id == id);
}