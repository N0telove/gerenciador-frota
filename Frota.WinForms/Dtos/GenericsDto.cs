using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Frota.WinForms.Dtos;

public record ApiResult<T>(
    bool Sucesso,
    T? Dados,
    HttpStatusCode StatusCode,
    string? Erro);