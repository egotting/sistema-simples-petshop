using System.Net.Mime;
using desafio_tecnico.application.services.Clientes.Interface;
using desafio_tecnico.domain.model.DTOs.ClientesDTO.Request;
using desafio_tecnico.domain.model.DTOs.ClientesDTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace desafio_tecnico.api.controllers;

[ApiController]
[Route("/clientes")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public class ClientesController(IClientesService service) : ControllerBase
{
    /// <summary>
    /// Cria um cliente.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     POST /clientes
    ///     {
    ///        "nome": "nomeDoCliente",
    ///     }
    ///
    /// </remarks>
    /// <param name="value">Cliente a ser criado</param>
    /// <returns>Um novo Cliente criado</returns>
    /// <response code="201">Retorna ok</response>
    /// <response code="400">Se os dados forem inválidos</response>
    [HttpPost]
    public async Task<IActionResult> PostAsync([FromBody] PostClienteRequestDTO body)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        await service.SaveAsync(body);
        return Ok();
    }

    /// <summary>
    /// Retorna todos os Clientes.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     GET /clientes
    ///
    /// </remarks>
    /// <returns>Uma lista de clientes</returns>
    /// <response code="200">Retorna a lista de clientes</response>
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var response = await service.GetAllAsync();
        return Ok(response);
    }

    /// <summary>
    /// Retorna um cliente.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     GET /clientes/1
    ///
    /// </remarks>
    /// <param name="id">ID do cliente</param>
    /// <returns>O cliente correspondente</returns>
    /// <response code="200">Retorna o cliente solicitado</response>
    /// <response code="404">Se o cliente não for encontrado</response>
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute] long id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var response = await service.GetByIdAsync(id);
        return Ok(response);
    }

    /// <summary>
    /// Atualiza completamente um cliente.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     PUT /clientes/1
    ///     {
    ///        "nome": "cliente atualizado"
    ///     }
    ///
    /// </remarks>
    /// <param name="id">ID do cliente a ser atualizado</param>
    /// <param name="value">Cliente com os novos dados</param>
    /// <returns>cliente atualizado</returns>
    /// <response code="200">Retorno 200</response>
    /// <response code="400">Se os dados forem inválidos</response>
    /// <response code="404">Se o item não for encontrado</response>
    [HttpPut]
    [Route("{id}")]
    public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] PutClienteRequestDTO body)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        await service.UpdateAsync(id, body);
        return Ok();
    }

    /// <summary>
    /// Remove um cliente.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     DELETE /clientes/1
    ///
    /// </remarks>
    /// <param name="id">ID do cliente a ser removido</param>
    /// <response code="204">cliente removido com sucesso</response>
    /// <response code="404">Se o cliente não for encontrado</response>
    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> DeleteAsync([FromRoute] long id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        await service.DeleteAsync(id);
        return Ok();
    }
}