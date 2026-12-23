namespace Frota.Api.Dtos;

public record LoginRequest(string Login, string Senha);

public record LoginResponse(
    string Token,
    DateTime ExpiraEm,
    int UsuarioId,
    string Login,
    string Perfil);