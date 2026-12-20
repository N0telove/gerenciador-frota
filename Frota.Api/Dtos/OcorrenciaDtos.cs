namespace Frota.Api.Dtos;

public record CriarOcorrenciaRequest(int IdViagem, string Descricao);

public record OcorrenciaResumoResponse(int Id, string Descricao, DateTime DataHora);

public record OcorrenciaDetalheResponse(int Id, int IdViagem, string Descricao, DateTime DataHora);