using desafio_tecnico.domain.data.repositories.Clientes.Interfaces;
using desafio_tecnico.domain.data.repositories.Pets.Interfaces;
using desafio_tecnico.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace desafio_tecnico.domain.data.repositories.Pets;

public class PetsRepository
    : IPetsRepository
{
    protected Context context { get; }
    protected DbSet<model.Entities.Pets> dbset { get; }

    public PetsRepository(
        Context context)
    {
        this.context = context;
        this.dbset = context.Set<model.Entities.Pets>();
    }

    public async ValueTask SavePets(long id, model.Entities.Pets pet)
    {
        var donoId = await context.Clientes.FindAsync(id);
        dbset.Entry(pet).State = EntityState.Added;
        pet.donoId = donoId.id;
        await context.AddAsync(pet);
        await context.SaveChangesAsync();
    }

    public async ValueTask<List<model.Entities.Pets>> GetAllPets(long donoId)
    {
        return await dbset
            .Include(p => p.agendamentos)!
            .Where(p => p.donoId == donoId)
            .ToListAsync();
    }
}