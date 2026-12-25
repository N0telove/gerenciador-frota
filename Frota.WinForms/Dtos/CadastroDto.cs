using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.WinForms.Dtos;

public record CriarUsuarioRequest(
    string Login,
    string Nome,
    string Senha,
    string Perfil);

public record UsuarioResponse(
    int Id,
    string Nome,
    string Perfil,
    bool Ativo);