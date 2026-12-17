using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Ocorrencia
{
    public int Id { get; set; }
    public required int IdViagem { get; set; }
    public required Viagem Viagem { get; set; }
    public required string Descricao { get; set; }
    public required DateTime DataHora { get; set; }
}
