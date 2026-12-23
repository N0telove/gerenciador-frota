using Frota.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Frota.Domain.Models;

public class Usuario
{
    public int Id { get; private set; }
    public string Login { get; private set; } = string.Empty;
    public string Nome { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public Perfil Perfil { get; private set; }
    public bool Ativo { get; private set; }

    private Usuario() { }

    public Usuario(string login, string nome, string senhaHash, Perfil perfil)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Login inválido.", nameof(login));
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome inválido.", nameof(nome));
        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new ArgumentException("Senha inválida.", nameof(senhaHash));

        Login = login.Trim();
        Nome = nome.Trim();
        SenhaHash = senhaHash;
        Perfil = perfil;
        Ativo = true;
    }

    public void AtivarConta()
    {
        if (Ativo == true)
            throw new InvalidOperationException("Conta já está ativada.");

        Ativo = true;
    }

    public void DesativarConta()
    {
        if (Ativo == false)
            throw new InvalidOperationException("Conta já está desativada.");

        Ativo = false;
    }

    public void EditarConta(string? senhaHash = null, string? nome = null)
    {
        if (string.IsNullOrWhiteSpace(senhaHash) && string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Dados inválidos.");

        if (!string.IsNullOrWhiteSpace(senhaHash))
            SenhaHash = senhaHash;
        if (!string.IsNullOrWhiteSpace(nome))
            Nome = nome.Trim();
    }
}
