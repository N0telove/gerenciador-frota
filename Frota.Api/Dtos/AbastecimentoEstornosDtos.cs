namespace Frota.Api.Dtos;

public record CriarAbastecimentoEstornoRequest(
    int AbastecimentoId,
    int GestorId,
    string Justificativa);

public record AbastecimentoEstornoResumoResponse(
    int Id,
    DateTime DataHora,
    string Justificativa);

public record AbastecimentoEstornoDetalheResponse(
    int Id,
    int AbastecimentoId,
    int GestorId,
    DateTime DataHora,
    string Justificativa);