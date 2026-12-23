using Frota.Domain.Models;
using static Frota.Domain.Enums.Perfil;

namespace Frota.Testes;

public class UsuarioTests
{
    private static Usuario CriarUsuarioValido() => new(
        login: "Note",
        nome: "Grey",
        senhaHash: "123456",
        perfil: OperadorPortaria);


    [Fact]
    public void AtivarConta_QuandoJaEstaAtivada_DeveLancarInvalidOperationException()
    {
        // Arrange
        var usuario = CriarUsuarioValido();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => usuario.AtivarConta());
    }

    [Fact]
    public void AtivarConta_QuandoEstaDesativada_DeveAtivarConta()
    {
        // Arrange
        var usuario = CriarUsuarioValido();

        // Act
        usuario.DesativarConta();
        usuario.AtivarConta();

        // Assert
        Assert.True(usuario.Ativo);
    }

    [Fact]
    public void DesativarConta_QuandoJaEstaDesativada_DeveLancarInvalidOperationException()
    {
        // Arrange
        var usuario = CriarUsuarioValido();

        // Act
        usuario.DesativarConta();

        // Assert
        Assert.Throws<InvalidOperationException>(() => usuario.DesativarConta());
    }

    [Fact]
    public void DesativarConta_QuandoEstaAtivada_DeveDesativarConta()
    {
        // Arrange
        var usuario = CriarUsuarioValido();

        // Act
        usuario.DesativarConta();

        // Assert
        Assert.False(usuario.Ativo);
    }

    [Fact]
    public void EditarConta_QuandoNaoTemParametro_DeveLancarArgumentException()
    {
        // Arrange
        var usuario = CriarUsuarioValido();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => usuario.EditarConta());
    }

    [Fact]
    public void EditarConta_QuandoTemParametro_DeveMudarEstado()
    {
        // Arrange
        var usuario = CriarUsuarioValido();

        // Act
        usuario.EditarConta(nome: "Note Leywin");

        Assert.Equal("Note Leywin", usuario.Nome);
        Assert.Equal("123456", usuario.SenhaHash);
    }
}