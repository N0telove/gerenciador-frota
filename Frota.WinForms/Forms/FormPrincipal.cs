using Frota.WinForms.Dtos;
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

    private async void BtnSair_click(object sender, EventArgs e)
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

    private void dgvUsuarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is not UsuarioResponse usuario)
            return;

        if (dgvUsuarios.Columns[e.ColumnIndex].Name == "colStatus")
        {
            e.Value = usuario.Ativo ? "Ativo" : "Desativado";
            e.FormattingApplied = true;
        }

        if (dgvUsuarios.Columns[e.ColumnIndex].Name == "colAcao")
        {
            var cell = dgvUsuarios.Rows[e.RowIndex].Cells[e.ColumnIndex];

            if (usuario.Ativo)
            {
                cell.Value = "Desativar";
                cell.Style.BackColor = Color.IndianRed;
                cell.Style.ForeColor = Color.White;
                cell.Style.SelectionBackColor = Color.Firebrick;
                cell.Style.SelectionForeColor = Color.White;
            }
            else
            {
                cell.Value = "Ativar";
                cell.Style.BackColor = Color.SeaGreen;
                cell.Style.ForeColor = Color.White;
                cell.Style.SelectionBackColor = Color.DarkGreen;
                cell.Style.SelectionForeColor = Color.White;
            }
        }
    }

    private async void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvUsuarios.Columns[e.ColumnIndex].Name != "colAcao") return;

        if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is not UsuarioResponse usuario)
            return;

        dgvUsuarios.Enabled = false;

        try
        {
            var resultado = usuario.Ativo
                ? await _apiClient.DesativarContaAsync(usuario.Id)
                : await _apiClient.AtivarUsuarioAsync(usuario.Id);

            if (!resultado.Sucesso)
            {
                MostrarAviso($"Erro ao alterar status ({(int)resultado.StatusCode}): {resultado.Erro}");
                return;
            }

            await CarregarUsuarioAsync();
        }
        catch (HttpRequestException)
        {
            MostrarAviso("Não foi possível conectar à API.");
        }
        finally
        {
            dgvUsuarios.Enabled = true;
        }
    }


    private void MostrarAviso(string mensagem)
    {
        lblAviso.Text = mensagem;
        pnlAviso.Visible = true;
        tmrAviso.Start();
    }

    private void tmrAviso_Tick(object sender, EventArgs e)
    {
        pnlAviso.Visible = false;
        tmrAviso.Stop();
    }

    private async void FormPrincipal_Load(object sender, EventArgs e)
    {
        if (_apiClient.PerfilAtual == "Gestor")
        {
            await CarregarUsuarioAsync();
        }
    }

    private async Task CarregarUsuarioAsync()
    {
        try
        {
            var resultado = await _apiClient.ListarUsuariosAsync();

            if (!resultado.Sucesso || resultado.Dados is null)
            {
                MostrarAviso($"Erro ao carregar usuários ({(int)resultado.StatusCode}): {resultado.Erro}");
                return;
            }

            dgvUsuarios.DataSource = resultado.Dados;
        }
        catch (HttpRequestException)
        {
            MostrarAviso("Não foi possível conectar à API.");
        }
    }
}