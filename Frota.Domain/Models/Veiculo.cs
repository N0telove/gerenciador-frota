using Frota.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Veiculo
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Modelo { get; private set; } = string.Empty;
    public int Ano { get; private set; }
    public string Placa { get; private set; } = string.Empty;
    public decimal CapacidadeCarga { get; private set; }
    public decimal QuilometragemAtual { get; private set; }
    public decimal QuilometragemUltimaManutencao { get; private set; }
    public int AnoIpva { get; private set; }
    public Estado Estado { get; private set; }

    private Veiculo() { }

    public Veiculo(string nome, string modelo, int ano, string placa,
            decimal quantidadeCarga, decimal kmAtual, int anoIpva, decimal? kmUltimaManutencao = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("É necessário atribuir um nome ao veículo.", nameof(nome));
        if (string.IsNullOrWhiteSpace(modelo))
            throw new ArgumentException("É necessário informar o modelo do veículo.", nameof(modelo));
        if (string.IsNullOrWhiteSpace(placa))
            throw new ArgumentException("É necessário informar a placa do veículo.", nameof(placa));
        if (quantidadeCarga <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantidadeCarga), "Quantidade de carga inválida.");
        if (kmAtual < 0)
            throw new ArgumentOutOfRangeException(nameof(kmAtual), "Quilometragem inválida.");

        var ultimaManutencao = kmUltimaManutencao ?? kmAtual;

        if (ultimaManutencao > kmAtual || ultimaManutencao < 0)
            throw new ArgumentException("Quilometragem da última manutenção inválida", nameof(ultimaManutencao));


        Nome = nome.Trim();
        Modelo = modelo.Trim();
        Ano = ano;
        Placa = placa.Trim().ToUpperInvariant();
        CapacidadeCarga = quantidadeCarga;
        QuilometragemAtual = kmAtual;
        QuilometragemUltimaManutencao = ultimaManutencao;
        AnoIpva = anoIpva;
        Estado = Estado.Disponivel;
    }

    public void IniciarViagem()
    {
        if (Estado != Estado.Disponivel)
            throw new InvalidOperationException("Não é permitido iniciar uma viagem com um veículo que não esteja disponível.");

        Estado = Estado.EmViagem;
    }

    public void FinalizarViagem(decimal kmFim)
    {
        if (Estado != Estado.EmViagem)
            throw new InvalidOperationException("Veículo não está em viagem.");
        if (kmFim < QuilometragemAtual)
            throw new ArgumentOutOfRangeException(nameof(kmFim), "Quilometragem não pode ser menor que a atual.");

        QuilometragemAtual = kmFim;
        Estado = Estado.Disponivel;
    }

    public void RegistrarManutencao()
    {
        if (Estado != Estado.Disponivel)
            throw new InvalidOperationException("Não é permitido registrar uma manutenção em um veículo que não esteja disponível.");

        Estado = Estado.Manutenção;
    }

    public void DisponibilizarVeiculo()
    {
        if (Estado != Estado.Manutenção)
            throw new InvalidOperationException("Veículo não está em manutenção.");

        Estado = Estado.Disponivel;
        QuilometragemUltimaManutencao = QuilometragemAtual;
    }
}