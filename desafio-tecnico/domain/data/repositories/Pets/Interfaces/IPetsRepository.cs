namespace desafio_tecnico.domain.data.repositories.Pets.Interfaces;

public interface IPetsRepository
{
    ValueTask SavePets(long id, model.Entities.Pets pet);
    ValueTask<List<model.Entities.Pets>> GetAllPets(long donoId);
}