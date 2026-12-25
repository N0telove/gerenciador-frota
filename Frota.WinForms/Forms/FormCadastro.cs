using Frota.WinForms.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace Frota.WinForms.Forms;

public partial class FormCadastro : Form
{
    private readonly ApiClient _apiClient;
    public FormCadastro(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;

        cbBoxPerfil.Items.AddRange(new object[] { "Gestor", "OperadorPortaria", "Motorista" });
        cbBoxPerfil.SelectedIndex = 1;
    }

    private async void btnCadastrar_click(object sender, EventArgs e)
    {
        lblErro.Visible = false;

        var nome = txtBoxNome.Text.Trim();
        var login = txtBoxLogin.Text.Trim();
        var senha = txtBoxSenha.Text;
        var perfil = cbBoxPerfil.SelectedItem?.ToString();

        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(perfil) || string.IsNullOrWhiteSpace(senha))
        {
            MostrarErro("Preencha os campos para realizar o cadastro.");
            return;
        }

        btnCadastro.Enabled = false;

        try
        {
            var resultado = await _apiClient.CriarUsuarioAsync(login, nome, senha, perfil);

            if (!resultado.Sucesso)
            {
                var mensagem = resultado.StatusCode switch
                {
                    HttpStatusCode.Conflict => "Já existe um usuário com esse login.",
                    HttpStatusCode.BadRequest => "Dados inválidos.",
                    HttpStatusCode.Forbidden => "Você não tem permissão para cadastrar usuários.",
                    HttpStatusCode.Unauthorized => "Sua sessão expirou. Faça login novamente.",
                    _ => $"Erro ao cadastrar usuário {(int)resultado.StatusCode}."
                };

                MostrarErro(mensagem);
                return;
            }

            MostrarAviso($"Usuário - {resultado.Dados?.Nome} - cadastrado com sucesso.");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (HttpRequestException)
        {
            MostrarErro("Não foi possível conectar à API. Verifique se ela está rodando.");
        }
        finally
        {
            btnCadastro.Enabled = true;
        }
    }

    private void MostrarErro(string mensagem)
    {
        lblErro.Text = mensagem;
        lblErro.Visible = true;
    }

    private void MostrarAviso(string mensagem)
    {
        lblAviso.Text = mensagem;
        pnlAviso.Visible = true;
        tmrAviso.Start();
    }

    private void tmrAviso_tick(object sender, EventArgs e)
    {
        pnlAviso.Visible = false;
        tmrAviso.Stop();
    }

    private void btnRetornar_click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void btnSenha_click(object sender, EventArgs e)
    {
        txtBoxSenha.UseSystemPasswordChar = !txtBoxSenha.UseSystemPasswordChar;

        btnSenha.Text = txtBoxSenha.UseSystemPasswordChar ? "Exibir" : "Ocultar";
    }
}
