using Frota.Domain.Models;
using static Frota.Domain.Enums.Resultado;

namespace Frota.Testes;

public class ViagemTests
{
    private static Viagem CriarViagemValida() => new(
        idMotorista: 1,
        idVeiculo: 1,
        idOperadorSaida: 1,
        kmInicial: 500
        );

    [Fact]
    public void ValidarViagem_ViagemJaConcluida_LancarInvalidOperationException()
    {
        // Arrange
        var viagem = CriarViagemValida();

        // Act
        viagem.ValidarViagem(1, 550);

        // Assert
        Assert.Throws<InvalidOperationException>(() => viagem.ValidarViagem(2, 600));
    }

    [Fact]
    public void ValidarViagem_ViagemNaoConcluida_AtualizarEstadoParaSucesso()
    {
        // Arrange
        var viagem = CriarViagemValida();

        // Act
        viagem.ValidarViagem(1, 550);

        // Assert
        Assert.Equal(Sucesso, viagem.Resultado);
        Assert.Equal(550, viagem.KmFinal);
    }

    [Fact]
    public void ValidarViagem_KmFinalMenorKmInicial_LancarArgumentOutOfRangeException()
    {
        // Arrange
        var viagem = CriarViagemValida();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => viagem.ValidarViagem(1, 499));
    }

    [Fact]
    public void EstornarViagem_ViagemNaoConcluida_LancarArgumentException()
    {
        // Arrange
        var viagem = CriarViagemValida();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => viagem.EstornarViagem());
    }

    [Fact]
    public void EstornarViagem_ViagemConcluida_AtualizarResultadoParaEstornado()
    {
        // Arrange
        var viagem = CriarViagemValida();

        // Act
        viagem.ValidarViagem(1, 600);
        viagem.EstornarViagem();

        // Assert
        Assert.Equal(Estornado, viagem.Resultado);
        Assert.Equal(600, viagem.KmFinal);
    }

    [Fact]
    public void CancelarViagem_ViagemConcluida_LancarInvalidOperationException()
    {
        // Arrange
        var viagem = CriarViagemValida();

        // Act
        viagem.ValidarViagem(1, 700);

        // Assert
        Assert.Throws<InvalidOperationException>(() => viagem.CancelarViagem(1, 750));
    }

    [Fact]
    public void CancelarViagem_ViagemNaoConcluida_AtualizarResultadoParaCancelado()
    {
        // Arrange
        var viagem = CriarViagemValida();

        // Act
        viagem.CancelarViagem(1, 800);

        // Assert
        Assert.Equal(Cancelado, viagem.Resultado);
        Assert.Equal(800, viagem.KmFinal);
    }
}
