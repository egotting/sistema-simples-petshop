using System.ComponentModel;
using System.Text.Json.Serialization;
using desafio_tecnico.domain.model.DTOs.Extensions;

namespace desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Request;

public record PostAgendamentoRequestDTO(
    long petId,
    string? agendamento_para,
    [property: JsonConverter(typeof(JsonParse))]
    DateTimeOffset? data_agendada);