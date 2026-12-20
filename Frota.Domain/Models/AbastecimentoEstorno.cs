using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class AbastecimentoEstorno
{
    public int Id { get; private set; }
    public  int IdAbastecimento { get; private set; }
    public int IdGestor { get; private set; }
    public DateTime DataHora { get; private set; }
    public string Justificativa { get; private set; } = string.Empty;

    private AbastecimentoEstorno() { }

    public AbastecimentoEstorno(int idAbastecimento, int idGestor, string justificativa)
    {
        if (idAbastecimento <= 0)
            throw new ArgumentOutOfRangeException(nameof(idAbastecimento), "Id inválido.");
        if (idGestor <= 0)
            throw new ArgumentOutOfRangeException(nameof(idGestor), "Id inválido.");
        if (string.IsNullOrWhiteSpace(justificativa))
            throw new ArgumentException("É necessário apresentar uma justificativa.", nameof(justificativa));

        IdAbastecimento = idAbastecimento;
        IdGestor = idGestor;
        Justificativa = justificativa.Trim();
        DataHora = DateTime.UtcNow;
    }
}
