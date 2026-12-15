using Frota.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Viagem
{
    public int Id { get; set; }
    public required int Idveiculo { get; set; }
    public required int IdMotorista { get; set; }
    public required int IdOperadorEntrada { get; set; }
    public required int IdOperadorSaida { get; set; }
    public required decimal KmInicio { get; set; }
    public required decimal KmFim { get; set; }
    public required DateTime HorarioEntrada { get; set; }
    public required DateTime HorarioSaida { get; set; }
    public required Resultado Resultado { get; set; }
}
