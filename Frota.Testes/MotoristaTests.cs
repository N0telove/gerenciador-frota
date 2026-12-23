using Frota.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Testes;

public class MotoristaTests
{
    private static Motorista CriarMotoristaValido() => new(
        usuarioId: 1,
        cpf: "12345678912",
        numeroCnh: "12345678912",
        categoriaCnh: "AB",
        validadeCnh: DateTime.Today.AddYears(5)
        );

    [Fact]
    public void AtualizarCnh_QuandoNaotemParametro_DeveLancarArgumentException()
    {
        // Arrange
        var motorista = CriarMotoristaValido();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => motorista.AtualizarCnh());
    }

    [Fact]
    public void AtualizarCnh_DataInvalida_DeveLancarArgumentOutOfRangeException()
    {
        // Arrange
        var motorista = CriarMotoristaValido();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => motorista.AtualizarCnh(DateTime.UtcNow.AddDays(-5)));
    }

    [Fact]
    public void AtualizarCnh_DadosValidos_DeveAtualizarEstado()
    {
        // Arrange
        var motorista = CriarMotoristaValido();

        // Act
        motorista.AtualizarCnh(DateTime.UtcNow.AddYears(5));

        Assert.Equal(DateTime.UtcNow.AddYears(5).Date, motorista.ValidadeCnh.Date);
        Assert.Equal("AB", motorista.CategoriaCnh);
    }

    [Fact]
    public void CnhEstaValida_ValidadeDentroDoPrazo_DeveRetornarTrue()
    {
        // Arrange
        var motorista = CriarMotoristaValido();

        // Act & Assert
        Assert.True(motorista.CnhEstaValida());
    }
}
