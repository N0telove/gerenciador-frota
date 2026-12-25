using Frota.WinForms.Services;

namespace Frota.WinForms;

public partial class FormLogin : Form
{
    private readonly ApiClient _apiClient;

    public FormLogin(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
    }

    private async void btnEntrarLogin_Click(object sender, EventArgs e)
    {
        lblErro.Visible = false;

        var login = txtboxLogin.Text.Trim();
        var senha = txtBoxSenha.Text;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(senha))
        {
            lblErro.Text = "Preencha login e senha.";
            lblErro.Visible = true;
            return;
        }

        btnEntrarLogin.Enabled = false;


        try
        {
            var resultado = await _apiClient.LoginAsync(login, senha);

            if (resultado is null)
            {
                lblErro.Text = "Login ou senha inválidos.";
                lblErro.Visible = true;
                txtBoxSenha.Clear();
                txtBoxSenha.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (HttpRequestException)
        {
            lblErro.Text = "Não foi possível conectar à API. Verifique se ela está rodando.";
            lblErro.Visible = true;
        }
        finally
        {
            btnEntrarLogin.Enabled = true;
        }
    }

    private void btnSenha_click(object sender, EventArgs e)
    {
        txtBoxSenha.UseSystemPasswordChar = !txtBoxSenha.UseSystemPasswordChar;

        btnSenha.Text = txtBoxSenha.UseSystemPasswordChar ? "Exibir" : "Ocultar";
    }
}
