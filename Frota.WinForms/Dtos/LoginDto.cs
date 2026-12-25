using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.WinForms.Dtos;

public record LoginRequest(string login, string senha);
public record LoginResponse(
    string Token,
    DateTime ExpiraEm,
    int UsuarioId,
    string Login,
    string Perfil);