using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class AbastecimentoEstorno
{
    public int Id { get; set; }
    public required int IdAbastecimento { get; set; }
    public required int IdGestor { get; set; }
    public required DateTime DataHora { get; set; }
    public required string Justificativa { get; set; }
}
