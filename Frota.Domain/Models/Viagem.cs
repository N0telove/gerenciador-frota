using Frota.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Viagem
{
    public int Id { get; private set; }
    public int IdVeiculo { get; private set; }
    public Veiculo? Veiculo { get; private set; }
    public Motorista? Motorista { get; private set; }
    public int IdMotorista { get; private set; }
    public int? IdOperadorEntrada { get; private set; }
    public int IdOperadorSaida { get; private set; }
    public decimal KmInicial { get; private set; }
    public decimal? KmFinal { get; private set; }
    public DateTime? HorarioRetorno { get; private set; }
    public DateTime HorarioSaida { get; private set; }
    public Resultado? Resultado { get; private set; }
    public ICollection<Ocorrencia> Ocorrencias { get; private set; } = [];

    private Viagem() { }

    public Viagem(int idVeiculo, int idMotorista, int idOperadorSaida, decimal kmInicial)
    {
        if (idVeiculo <= 0)
            throw new ArgumentOutOfRangeException(nameof(idVeiculo), "Id inválido.");
        if (idMotorista <= 0)
            throw new ArgumentOutOfRangeException(nameof(idMotorista), "Id inválido.");
        if (idOperadorSaida <= 0)
            throw new ArgumentOutOfRangeException(nameof(idOperadorSaida), "Id inválido.");
        if (kmInicial < 0)
            throw new ArgumentOutOfRangeException(nameof(kmInicial), "Quilometragem inicial inválida.");

        IdVeiculo = idVeiculo;
        IdMotorista = idMotorista;
        IdOperadorSaida = idOperadorSaida;
        KmInicial = kmInicial;
        HorarioSaida = DateTime.UtcNow;
    }

    private void FinalizarViagem(int idOperadorEntrada, decimal kmFinal)
    {
        if (Resultado.HasValue)
            throw new InvalidOperationException("Viagem já concluída.");

        if (idOperadorEntrada <= 0)
            throw new ArgumentOutOfRangeException(nameof(idOperadorEntrada), "Id inválido.");
        if (kmFinal < 0)
            throw new ArgumentOutOfRangeException(nameof(kmFinal), "Quilometragem final inválida.");
        if (kmFinal < KmInicial)
            throw new ArgumentOutOfRangeException(nameof(kmFinal), "Quilometragem Final não pode ser menor que inicial.");
        if (HorarioRetorno.HasValue)
            throw new ArgumentOutOfRangeException(nameof(HorarioRetorno), "A viagem já foi realizada, não é possível finalizá-la novamente.");

        IdOperadorEntrada = idOperadorEntrada;
        KmFinal = kmFinal;
        HorarioRetorno = DateTime.UtcNow;
    }

    public void RegistrarOcorrencia(Ocorrencia ocorrencia)
    {
        if (ocorrencia is null)
            throw new ArgumentException("Ocorrência inválida.", nameof(ocorrencia));

        Ocorrencias.Add(ocorrencia);
    }

    public void EstornarViagem()
    {
        if (Resultado is null)
            throw new InvalidOperationException("Não é possível estornar uma viagem que não foi finalizada.");

        Resultado = Enums.Resultado.Estornado;
    }
    public void CancelarViagem(int idOperadorEntrada, decimal kmFinal)
    {
        FinalizarViagem(idOperadorEntrada, kmFinal);
        Resultado = Enums.Resultado.Cancelado;
    }
    public void ValidarViagem(int idOperadorEntrada, decimal kmFinal)
    {
        FinalizarViagem(idOperadorEntrada, kmFinal);
        Resultado = Enums.Resultado.Sucesso;
    }

}