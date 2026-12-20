using Frota.Domain.Enums;
using Frota.Domain.Models;

namespace Frota.Api.Dtos;

public record CriarViagemRequest(
    int VeiculoId,
    int MotoristaId,
    int OperadorSaidaId,
    decimal KmInicial);

public record ViagemResumoResponse(
    int Id,
    decimal KmInicial,
    decimal? KmFinal,
    DateTime HorarioSaida,
    DateTime? HorarioRetorno,
    Resultado? Resultado);

public record ViagemDetalheResponse(
    int Id,
    int VeiculoId,
    int MotoristaId,
    int? OperadorEntradaId,
    int OperadorSaidaId,
    decimal KmInicial,
    decimal? KmFinal,
    DateTime HorarioSaida,
    DateTime? HorarioRetorno,
    Resultado? Resultado,
    ICollection<Ocorrencia>? Ocorrencias);

public record FinalizarViagem(int IdOperadorRetorno, decimal KmFinal);