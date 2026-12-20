using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Abastecimento
{
    public int Id { get; private set; }
    public int IdVeiculo { get; private set; }
    public int IdMotorista { get; private set; }
    public DateTime DataHora { get; private set; }
    public decimal QuantidadeLitros { get; private set; }
    public decimal ValorTotal { get; private set; }
    public decimal OdometroKm { get; private set; }

    private Abastecimento() { }

    public Abastecimento(int idVeiculo, int idMotorista, decimal quantidadeLitros,
            decimal valorTotal, decimal odometroKm)
    {
        if (idVeiculo <= 0)
            throw new ArgumentOutOfRangeException(nameof(idVeiculo), "Id inválido.");
        if (idMotorista <= 0)
            throw new ArgumentOutOfRangeException(nameof(idMotorista), "Id inválido.");
        if (quantidadeLitros <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantidadeLitros), "A quantidade de litros deve ser positiva.");
        if (valorTotal <= 0)
            throw new ArgumentOutOfRangeException(nameof(valorTotal), "Valor total inválido.");
        if (odometroKm < 0)
            throw new ArgumentOutOfRangeException(nameof(odometroKm), "Quilometragem presente no odômetro é inválida.");


        IdVeiculo = idVeiculo;
        IdMotorista = idMotorista;
        QuantidadeLitros = quantidadeLitros;
        ValorTotal = valorTotal;
        OdometroKm = odometroKm;
        DataHora = DateTime.UtcNow;
    }

}