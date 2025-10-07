using desafio_tecnico.application.services.Clientes.Interface;
using desafio_tecnico.domain.data.repositories.Clientes.Interfaces;
using desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Response;
using desafio_tecnico.domain.model.DTOs.ClientesDTO.Request;
using desafio_tecnico.domain.model.DTOs.ClientesDTO.Response;
using desafio_tecnico.domain.model.DTOs.PetsDTO.Response;
using desafio_tecnico.domain.model.Entities;

namespace desafio_tecnico.application.services.Clientes;

public class ClientesService(IClientesRepository repository) : IClientesService
{
    public async Task SaveAsync(PostClienteRequestDTO request)
    {
        if (string.IsNullOrEmpty(request.nome))
        {
            throw new ArgumentException("Não pode ser nulo");
        }

        var entity = new domain.model.Entities.Clientes(request.nome);
        await repository.SaveAsync(entity);
    }

    public async Task<List<GetClienteResponseDTO>> GetAllAsync()
    {
        var response = await repository.GetAll();
        return response.Select(c => new GetClienteResponseDTO
        (
            c.id,
            c.name,
            c.pets.Select(p => new GetPetsResponseDTO(
                p.donoId,
                p.nome,
                p.agendamentos.Select(a => new GetAgendamentosResponseDTO(
                    a.petId,
                    a.pet.nome,
                    a.status.ToString(),
                    a.agendamento_para,
                    a.data_agendada
                ))
            ))
        )).ToList();
    }

    public async Task<GetClienteResponseDTO> GetByIdAsync(long id)
    {
        var response = await repository.GetByIdAsync(id);
        return new GetClienteResponseDTO(
            response.id,
            response.name,
            response.pets.Select(p => new GetPetsResponseDTO(
                p.donoId,
                p.nome,
                p.agendamentos.Select(a => new GetAgendamentosResponseDTO(
                    a.petId,
                    a.pet.nome,
                    a.status.ToString(),
                    a.agendamento_para,
                    a.data_agendada
                ))
            ))
        );
    }

    public async Task UpdateAsync(long id, PutClienteRequestDTO request)
    {
        var existing = await repository.IsExists(id);
        if (!existing)
            throw new ArgumentException("Usuario não existe");

        if (string.IsNullOrEmpty(request.nome))
            throw new ArgumentException("Não pode ser nulo");

        var response = new domain.model.Entities.Clientes(request.nome);
        await repository.UpdateAsync(id, response);
    }

    public async Task DeleteAsync(long id)
    {
        await repository.DeleteAsync(id);
    }
}