using Frota.WinForms.Forms;
using Frota.WinForms.Services;

namespace Frota.WinForms;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        var apiClient = new ApiClient(" http://localhost:5119/api/");

        while (true)
        {
            using var formLogin = new FormLogin(apiClient);
            if (formLogin.ShowDialog() != DialogResult.OK)
                break;

            using var formPrincipal = new FormPrincipal(apiClient);
            var resultado = formPrincipal.ShowDialog();

            if (resultado != DialogResult.Retry)
                break;
        }
    }
}