using Frota.Domain.Enums;

namespace Frota.Api.Dtos;

public record CriarUsuarioRequest(
    string Login,
    string Nome,
    string SenhaHash,
    Perfil Perfil);

public record UsuarioResumoResponse(
    int Id,
    string Nome,
    Perfil Perfil,
    bool Ativo);

public record UsuarioDetalheResponse(
    int Id,
    string Login,
    string Nome,
    Perfil Perfil,
    bool Ativo);

public record AtualizarDadosRequest(
    string? SenhaHash,
    string? Nome
    );