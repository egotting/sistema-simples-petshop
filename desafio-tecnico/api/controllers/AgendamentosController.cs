using System.Net.Mime;
using desafio_tecnico.application.services.Agendamentos.Interface;
using desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Request;
using desafio_tecnico.domain.model.ENUM;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace desafio_tecnico.api.controllers;

[ApiController]
[Route("/agendamentos")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public class AgendamentosController(IAgendamentosService service) : ControllerBase
{
    /// <summary>
    /// Cria um agendamento.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     POST /agendamentos
    ///     {
    ///        "nome": "Item1"
    ///     }
    ///
    /// </remarks>
    /// <param name="value">Objeto a ser criado</param>
    /// <returns>Um novo item criado</returns>
    /// <response code="201">Retorna o novo agendamento criado</response>
    /// <response code="400">Agendamento Invalidos</response>
    [HttpPost]
    public async Task<IActionResult> PostAsync([FromBody] PostAgendamentoRequestDTO request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        await service.CreateAgendamentoAsync(request);
        return Ok();
    }

    /// <summary>
    /// Retorna todos os agendamentos.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     GET /agendamentos
    ///
    /// </remarks>
    /// <returns>Uma lista de agendamentos</returns>
    /// <response code="200">Retorna a lista de agendamentos</response>
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var response = await service.ListaAgendamentosAsync();
        return Ok(response);
    }

    /// <summary>
    /// Atualiza completamente um agendamento.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     PUT /agendamentos/1/status
    ///     {
    ///        Seleciona um status:
    ///             AGENDADO
    ///             CONCLUIDO
    ///             CANCELADO
    ///     }
    ///
    /// </remarks>
    /// <param name="id">ID do agendamento a ser atualizado</param>
    /// <param name="value">Objeto com os novos dados</param>
    /// <returns>Agendamento Atualizado</returns>
    /// <response code="200">Agendamento Atualizado</response>
    /// <response code="400">Se os agendamentos forem inválidos</response>
    /// <response code="404">Se o agendamentos não for encontrado</response>
    [HttpPatch]
    [Route("{id}/status")]
    public async Task<IActionResult> PatchAsync([FromRoute] long id, [FromQuery] StatusAgendamento status)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        await service.AlterarStatusDoAgendamento(id, status);
        return Ok();
    }
}