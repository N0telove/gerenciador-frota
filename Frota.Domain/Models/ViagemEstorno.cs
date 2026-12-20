using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class ViagemEstorno
{
    public int Id { get; private set; }
    public int IdViagem { get; private set; }
    public int IdGestor { get; private set; }
    public DateTime DataHora { get; private set; }
    public string Justificativa { get; private set; } = string.Empty;

    private ViagemEstorno() { }

    public ViagemEstorno(int idViagem, int idGestor, string justificativa)
    {
        if (idViagem <= 0)
            throw new ArgumentOutOfRangeException(nameof(idViagem), "Id inválido.");
        if (idGestor <= 0)
            throw new ArgumentOutOfRangeException(nameof(idGestor), "Id inválido.");
        if (string.IsNullOrWhiteSpace(justificativa))
            throw new ArgumentException("Justificativa inválida.", nameof(justificativa));

        IdViagem = idViagem;
        IdGestor = idGestor;
        Justificativa = justificativa.Trim();
        DataHora = DateTime.UtcNow;
    }

}
