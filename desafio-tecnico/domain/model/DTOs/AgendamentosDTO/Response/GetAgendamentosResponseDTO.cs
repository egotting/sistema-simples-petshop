using System.ComponentModel;
using System.Text.Json.Serialization;
using desafio_tecnico.domain.model.DTOs.Extensions;
using desafio_tecnico.domain.model.ENUM;

namespace desafio_tecnico.domain.model.DTOs.AgendamentosDTO.Response;

public record GetAgendamentosResponseDTO(
    long agendamentoId,
    string nome,
    string status,
    string? agendado_para,
    [property: JsonConverter(typeof(JsonParse))]
    DateTimeOffset? data_agendada);