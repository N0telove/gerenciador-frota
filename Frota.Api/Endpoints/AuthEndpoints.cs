using Frota.Api.Dtos;
using Frota.Api.Services;
using Frota.Domain.Models;
using Frota.Infra.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.IdentityModel.Tokens.Jwt;

namespace Frota.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Autenticação");

        group.MapPost("/login", async (
            LoginRequest request,
            AppDbContext context,
            TokenService tokenService,
            IPasswordHasher<Usuario> PasswordHasher) =>
        {
            var loginNormalizado = request.Login.Trim();

            var usuario = await context.Usuarios
                .FirstOrDefaultAsync(u => u.Login == loginNormalizado);

            if (usuario is null || !usuario.Ativo)
                return Results.Unauthorized();

            var resultadoSenha = PasswordHasher.VerifyHashedPassword(
                usuario,
                usuario.SenhaHash,
                request.Senha);

            if (resultadoSenha == PasswordVerificationResult.Failed)
                return Results.Unauthorized();

            var token = tokenService.GerarToken(usuario);
            var expiraEm = DateTime.UtcNow.AddMinutes(30);

            return Results.Ok(new LoginResponse(
                token,
                expiraEm,
                usuario.Id,
                usuario.Login,
                usuario.Perfil.ToString()));
        }).AllowAnonymous();

        group.MapPost("/logout", (HttpContext httpContext, IMemoryCache cache) =>
        {
            var jti = httpContext.User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            var expClaim = httpContext.User.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;

            if (jti is null)
                return Results.BadRequest(new { mensagem = "Token inválido." });

            var expiraEm = DateTimeOffset.UtcNow.AddMinutes(30);
            if (long.TryParse(expClaim, out var expUnix))
                expiraEm = DateTimeOffset.FromUnixTimeSeconds(expUnix);

            cache.Set($"blacklist:{jti}", true, new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = expiraEm
            });

            return Results.NoContent();
        }).RequireAuthorization();
    }

}