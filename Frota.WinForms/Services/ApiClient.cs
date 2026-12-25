using Frota.WinForms.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Frota.WinForms.Services;

public class ApiClient
{

    private readonly JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
    private readonly HttpClient _http;

    public string? PerfilAtual { get; private set; }
    public string? LoginAtual { get; private set; }

    public ApiClient(string baseUrl)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };
    }

    public void DefinirToken(string token, string login, string perfil)
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        LoginAtual = login;
        PerfilAtual = perfil;
    }

    public void LimparToken()
    {
        _http.DefaultRequestHeaders.Authorization = null;
        LoginAtual = null;
        PerfilAtual = null;
    }

    public async Task<LoginResponse?> LoginAsync(string login, string senha)
    {
        var response = await _http.PostAsJsonAsync("auth/login", new LoginRequest(login, senha), options);

        if (!response.IsSuccessStatusCode)
            return null;

        var dados = await response.Content.ReadFromJsonAsync<LoginResponse>(options);
        if (dados is not null)
        {
            DefinirToken(dados.Token, dados.Login, dados.Perfil);
        }

        return dados;

    }

    public async Task LogoutAsync()
    {
        try
        {
            await _http.PostAsync("auth/logout", null);
        }
        finally
        {
            LimparToken();
        }
    }

    public async Task<ApiResult<UsuarioResponse>> CriarUsuarioAsync(string login, string nome, string senha, string perfil)
    {
        var response = await _http.PostAsJsonAsync("usuarios", new CriarUsuarioRequest(
            login, nome, senha, perfil), options);

        if (!response.IsSuccessStatusCode)
        {
            var erro = await response.Content.ReadAsStringAsync();
            return new ApiResult<UsuarioResponse>(
                Sucesso: false,
                Dados: null,
                StatusCode: response.StatusCode,
                Erro: erro);
        }

        var usuario = await response.Content.ReadFromJsonAsync<UsuarioResponse>(options);

        return new ApiResult<UsuarioResponse>(
            Sucesso: true,
            Dados: usuario,
            StatusCode: response.StatusCode,
            Erro: null);

    }

}