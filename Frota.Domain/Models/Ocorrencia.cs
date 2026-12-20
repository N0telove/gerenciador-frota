using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Ocorrencia
{
    public int Id { get; private set; }
    public int IdViagem { get; private set; }
    public Viagem? Viagem { get; private set; }
    public string Descricao { get; private set; } = string.Empty;
    public DateTime DataHora { get; private set; }

    private Ocorrencia() { }

    public Ocorrencia(int idViagem, string descricao)
    {
        if (idViagem <= 0)
            throw new ArgumentOutOfRangeException(nameof(idViagem), "Id inválido.");
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição inválida.", nameof(descricao));

        IdViagem = idViagem;
        Descricao = descricao;
        DataHora = DateTime.UtcNow;
    }


}
