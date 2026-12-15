using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Abastecimento
{
    public int Id { get; set; }
    public required int IdVeiculo { get; set; }
    public required int IdMotorista { get; set; }
    public required DateTime DataHora { get; set; }
    public required float QuantidadeLitros { get; set; }
    public required decimal ValorTotal { get; set; }
    public required decimal OdometroKm { get; set; }
}
