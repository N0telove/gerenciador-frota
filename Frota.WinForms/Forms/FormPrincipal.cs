using Frota.WinForms.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Frota.WinForms.Forms;

public partial class FormPrincipal : Form
{
    private readonly ApiClient _apiClient;

    public FormPrincipal(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;

        lblPerfil.Text = $"Usuário: {_apiClient.LoginAtual} - {_apiClient.PerfilAtual}";

        btnCadastrar.Enabled = _apiClient.PerfilAtual == "Gestor";
    }

    private async void btnSair_click(object sender, EventArgs e)
    {
        btnSair.Enabled = false;
        try
        {
            await _apiClient.LogoutAsync();
        }
        finally
        {
            Close();
        }
    }

    private void btnCadastrarUsuario_click(object sender, EventArgs e)
    {
        using var formCadastro = new FormCadastro(_apiClient);
        var resultado = formCadastro.ShowDialog(this);

        if (resultado == DialogResult.OK)
        {

        }
    }

    private void btnCadastrar_EnabledChanged(object sender, EventArgs e)
    {
        if (btnCadastrar.Enabled)
        {
            btnCadastrar.BackColor = Color.RoyalBlue;
            btnCadastrar.ForeColor = Color.White;
        }
        else
        {
            btnCadastrar.BackColor = Color.FromArgb(100, Color.RoyalBlue);
            btnCadastrar.ForeColor = Color.FromArgb(150, Color.White);
        }
    }
}
