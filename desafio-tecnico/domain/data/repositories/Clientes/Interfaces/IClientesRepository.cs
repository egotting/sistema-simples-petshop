namespace desafio_tecnico.domain.data.repositories.Clientes.Interfaces;

public interface IClientesRepository
{
    ValueTask SaveAsync(model.Entities.Clientes entity);
    Task UpdateAsync(long id, model.Entities.Clientes entity);
    ValueTask<model.Entities.Clientes> GetByIdAsync(long id);
    ValueTask<List<model.Entities.Clientes>> GetAll();
    Task DeleteAsync(long id);
    Task<bool> IsExists(long id);
}