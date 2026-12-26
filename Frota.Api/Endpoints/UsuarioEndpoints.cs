using Frota.Api.Dtos;
using Frota.Domain.Models;
using Frota.Infra.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Frota.Api.Endpoints;

public static class UsuarioEndpoints
{
    public static void MapUsuarioEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/usuarios").WithTags("Usuarios").RequireAuthorization();

        group.MapGet("/", async (AppDbContext context) =>
        {
            var usuarios = await context.Usuarios
            .AsNoTracking()
            .Select(u => new UsuarioResumoResponse(
                u.Id,
                u.Nome,
                u.Perfil,
                u.Ativo))
            .ToListAsync();

            return Results.Ok(usuarios);
        }).RequireAuthorization("Operacional");

        group.MapGet("/{id:int}", async (int id, AppDbContext context) =>
        {
            var usuario = await context.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new UsuarioDetalheResponse(
                u.Id,
                u.Login,
                u.Nome,
                u.Perfil,
                u.Ativo
                ))
            .FirstOrDefaultAsync();

            return usuario is null ? Results.NotFound() : Results.Ok(usuario);
        }).WithName("ObterUsuarioPorId").RequireAuthorization("Operacional");

        group.MapPost("/", async (CriarUsuarioRequest request, AppDbContext context, IPasswordHasher<Usuario> passwordHasher) =>
        {
            if (string.IsNullOrWhiteSpace(request.Login))
                return Results.BadRequest(new { mensagem = $"Login inválido: {request.Login}." });

            var loginNormalizado = request.Login.Trim();
            
            var loginExiste = await context.Usuarios.AnyAsync(u => u.Login == loginNormalizado);
            if (loginExiste)
                return Results.Conflict(new { mensagem = $"Login já cadastrado: {loginNormalizado}." });

            var senhaHash = passwordHasher.HashPassword(null!, request.Senha);


            var usuario = new Usuario(
                loginNormalizado,
                request.Nome,
                senhaHash,
                request.Perfil
                );

            context.Usuarios.Add(usuario);
            await context.SaveChangesAsync();

            var response = new UsuarioDetalheResponse(
                usuario.Id, usuario.Login, usuario.Nome, usuario.Perfil, usuario.Ativo);

            return Results.CreatedAtRoute("ObterUsuarioPorId", new { id = usuario.Id }, response);
        }).RequireAuthorization("ApenasGestor");

        group.MapPatch("/{id:int}/ativarConta", async (int id, AppDbContext context) =>
        {
            var usuario = await context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario is null)
                return Results.NotFound();

            usuario.AtivarConta();
            await context.SaveChangesAsync();

            return Results.NoContent();
        });

        group.MapPatch("/{id:int}/desativarConta", async (
            int id,
            ClaimsPrincipal user,
            AppDbContext context) =>
        {
            var idClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out var usuarioLogadoId) && usuarioLogadoId == id)
            {
                return Results.BadRequest(new { mensagem = "Você não pode desativar a própria conta."});
            }

            var usuario = await context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario is null)
                return Results.NotFound();

            usuario.DesativarConta();
            await context.SaveChangesAsync();

            return Results.NoContent();
        });

        group.MapPatch("/{id:int}/editarConta", async (int id, AtualizarDadosRequest request, AppDbContext context) =>
        {
            var usuario = await context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario is null)
                return Results.NotFound();

            usuario.EditarConta(request.Senha, request.Nome);
            await context.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}