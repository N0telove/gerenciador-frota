namespace Frota.Api.Dtos;

public record CriarViagemEstornoRequest(
    int ViagemId,
    int GestorId,
    int OperadorEntradaId,
    decimal KmFinal,
    string Justificativa);

public record ViagemEstornoResumoResponse(
    int Id,
    DateTime DataHora,
    string Justificativa);

public record ViagemEstornoDetalheResponse(
    int Id,
    int ViagemId,
    int GestorId,
    DateTime DataHora,
    string Justificativa);