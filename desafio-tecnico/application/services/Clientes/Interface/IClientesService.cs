using desafio_tecnico.domain.model.DTOs.ClientesDTO.Request;
using desafio_tecnico.domain.model.DTOs.ClientesDTO.Response;

namespace desafio_tecnico.application.services.Clientes.Interface;

public interface IClientesService
{
    Task SaveAsync(PostClienteRequestDTO request);
    Task<List<GetClienteResponseDTO>> GetAllAsync();
    Task<GetClienteResponseDTO> GetByIdAsync(long id);
    Task UpdateAsync(long id, PutClienteRequestDTO request);
    Task DeleteAsync(long id);
}