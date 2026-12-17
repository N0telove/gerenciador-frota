using Frota.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Usuario
{
    public int Id { get; set; }
    public required string Login { get; set; }
    public required string Nome { get; set; }
    public required string SenhaHash { get; set; }
    public required Perfil Perfil { get; set; }
    public required bool Ativo { get; set; }
}
