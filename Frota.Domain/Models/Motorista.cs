using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Motorista
{
    public int Id { get; set; }
    public required int UsuarioId { get; set; }
    public required string Cpf { get; set; }
    public required int NumeroCnh { get; set; }
    public required string CategoriaCnh { get; set; }
    public required DateTime ValidadeCnh { get; set; }
}
