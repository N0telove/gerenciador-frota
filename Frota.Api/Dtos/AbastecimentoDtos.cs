namespace Frota.Api.Dtos;

public record CriarAbastecimentoRequest(
    int VeiculoId,
    int MotoristaId,
    decimal QuantidadeLitros,
    decimal ValorTotal,
    decimal OdometroKm);

public record AbastecimentoResumoResponse(
    int Id,
    decimal QuantidadeLitros,
    decimal ValorTotal,
    decimal OdometroKm);

public record AbastecimentoDetalheResponse(
    int Id,
    int VeiculoId,
    int MotoristaId,
    decimal QuantidadeLitros,
    decimal ValorTotal,
    DateTime DataHora,
    decimal OdometroKm);