namespace Frota.Api.Dtos;

public record CriarMotoristaRequest(
    int UsuarioId,
    string Cpf,
    string NumeroCnh,
    string CategoriaCnh,
    DateTime ValidadeCnh);

public record MotoristaResumoResponse(
    int Id,
    string Cpf,
    string CategoriaCnh);

public record MotoristaDetalheResponse(
    int Id,
    int UsuarioId,
    string Cpf,
    string NumeroCnh,
    string CategoriaCnh,
    DateTime ValidadeCnh);

public record AtualizarCnhRequest(DateTime ValidadeCnh, string? CategoriaCnh = null);