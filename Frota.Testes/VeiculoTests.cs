using static Frota.Domain.Enums.Estado;
using Frota.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Testes;

public class VeiculoTests
{
    private static Veiculo CriarVeiculoValido() => new(
        nome: "Caminhão 01",
        placa: "ABC1D23",
        modelo: "Volvo FH",
        ano: 2024,
        quantidadeCarga: 15000,
        kmAtual: 10000,
        kmUltimaManutencao: 5000,
        anoIpva: 2026);

    [Fact]
    public void DisponibilizarVeiculo_QuandoJaEstaDisponivel_DeveLancarInvalidOperationException()
    {
        // Arrange
        var veiculo = CriarVeiculoValido();


        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => veiculo.DisponibilizarVeiculo());
    }

    [Fact]
    public void DisponibilizarVeiculo_QuandoEstaEmManutencao_DeveAlterarEstados()
    {
        // Arrange
        var veiculo = CriarVeiculoValido();

        // Act
        veiculo.RegistrarManutencao();
        veiculo.DisponibilizarVeiculo();

        // Assert
        Assert.Equal(Disponivel, veiculo.Estado);
        Assert.Equal(veiculo.QuilometragemAtual, veiculo.QuilometragemUltimaManutencao);
    }

    [Fact]
    public void RegistrarManutencao_QuandoNaoEstaDisponivel_DeveLancarInvalidOperationException()
    {
        // Arrange
        var veiculo = CriarVeiculoValido();

        // Act
        veiculo.IniciarViagem();

        // Assert
        Assert.Throws<InvalidOperationException>(() => veiculo.RegistrarManutencao());
    }

    [Fact]
    public void RegistrarManutencao_QuandoEstaDisponivel_DeveAlterarEstado()
    {
        // Arrange
        var veiculo = CriarVeiculoValido();

        // Act
        veiculo.RegistrarManutencao();

        // Assert
        Assert.Equal(Manutenção, veiculo.Estado);
    }

    [Fact]
    public void IniciarViagem_QuandoNaoEstaDisponivel_DeveLancarInvalidOperationException()
    {
        // Arrange
        var veiculo = CriarVeiculoValido();

        // Act
        veiculo.RegistrarManutencao();

        // Assert
        Assert.Throws<InvalidOperationException>(() => veiculo.IniciarViagem());
    }

    [Fact]
    public void IniciarViagem_QuandoEstaDisponivel_DeveSerSucesso()
    {
        // Arrange
        var veiculo = CriarVeiculoValido();

        // Act
        veiculo.IniciarViagem();

        // Assert
        Assert.Equal(EmViagem, veiculo.Estado);
    }
}
