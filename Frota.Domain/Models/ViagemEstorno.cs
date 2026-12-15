using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class ViagemEstorno
{
    public int Id { get; set; }
    public required int IdViagem { get; set; }
    public required int IdGestor { get; set; }
    public required DateTime DataHora { get; set; }
    public required string Justificativa { get; set; }

}
