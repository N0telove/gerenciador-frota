using Frota.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Veiculo
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Modelo { get; set; }
    public required DateOnly Ano { get; set; }
    public required string Placa { get; set; }
    public required decimal CapacidadeCarga { get; set; }
    public required decimal QuilometragemAtual { get; set; }
    public required decimal QuilometragemUltimaManutencao { get; set; }
    public int AnoIpva { get; set; }
    public required Estado Estado { get; set; }
}
