using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Domain.Models;

public class Motorista
{
    public int Id { get; private set; }
    public int UsuarioId { get; private set; }
    public string Cpf { get; private set; } = string.Empty;
    public string NumeroCnh { get; private set; } = string.Empty;
    public string CategoriaCnh { get; private set; } = string.Empty;
    public DateTime ValidadeCnh { get; private set; }

    private Motorista() { }

    public Motorista(int usuarioId, string cpf, string numeroCnh, string categoriaCnh, DateTime validadeCnh)
    {
        if (usuarioId <= 0)
            throw new ArgumentOutOfRangeException(nameof(usuarioId), "Id inválido.");
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentException("Cpf inválido.", nameof(cpf));
        if (string.IsNullOrWhiteSpace(categoriaCnh))
            throw new ArgumentException("Categoria inválida.", nameof(categoriaCnh));
        if (string.IsNullOrWhiteSpace(numeroCnh) || numeroCnh.Length < 11)
            throw new ArgumentException("Informações presentes na cnh inválida.", nameof(numeroCnh));
        if (validadeCnh < DateTime.UtcNow)
            throw new ArgumentOutOfRangeException(nameof(validadeCnh), "Data inválida.");


        UsuarioId = usuarioId;
        Cpf = cpf.Trim();
        NumeroCnh = numeroCnh;
        CategoriaCnh = categoriaCnh;
        ValidadeCnh = validadeCnh.Date;
    }

    public void AtualizarCnh(DateTime? validade = null, string? categoria = null)
    {
        if (validade is null && string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("Dados inválidos.");

        if (validade is not null)
        {
            if (validade < DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(nameof(validade), "Data inválida.");
            ValidadeCnh = validade.Value.Date;
        }

        if (!string.IsNullOrWhiteSpace(categoria))
            CategoriaCnh = categoria;
    }

    public bool CnhEstaValida() => ValidadeCnh.Date >= DateTime.UtcNow.Date;
}