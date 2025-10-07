using System.Net.Mime;
using desafio_tecnico.application.services.Pets.Interfaces;
using desafio_tecnico.domain.model.DTOs.PetsDTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace desafio_tecnico.api.controllers;

[ApiController]
[Route("{donoId}/pets")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public class PetsController(IPetsServices pets) : ControllerBase
{
    /// <summary>
    /// Adiciona um pet ao cliente.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     POST 1/pets
    ///     {
    ///        "nome": "nomePet",
    ///     }
    ///
    /// </remarks>
    /// <param name="value">Pet a ser vinculado</param>
    /// <returns>Um novo pet vinculado</returns>
    /// <response code="201">Pet Vinculado</response>
    /// <response code="400">Se os dados forem inválidos</response>
    [HttpPost]
    public async Task<IActionResult> PostAsync([FromRoute] long donoId, [FromBody] PostPetsRequestDTO request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        await pets.SavePetsAsync(donoId, request);
        return Ok();
    }

    /// <summary>
    /// Retorna todos os itens da To-do list.
    /// </summary>
    /// <remarks>
    /// Exemplo:
    ///
    ///     GET 1/pets
    ///
    /// </remarks>
    /// <returns>Uma lista de pets do cliente</returns>
    /// <response code="200">Retorna a lista de pets</response>
    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromRoute] long donoId)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var response = await pets.GetListaPetsDoClienteAsync(donoId);
        return Ok(response);
    }
}