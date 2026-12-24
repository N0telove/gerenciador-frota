using Frota.Api.Dtos;
using Frota.Domain.Models;
using Frota.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Frota.Api.Endpoints;

public static class MotoristaEndpoints
{

    public static void MapMotoristaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/motoristas")
            .WithTags("Motoristas").RequireAuthorization();

        group.MapGet("/", async (AppDbContext context) =>
        {
            var motoristas = await context.Motoristas
                            .AsNoTracking()
                            .Select(v => new MotoristaResumoResponse(
                                v.Id,
                                v.Cpf,
                                v.CategoriaCnh))
                            .ToListAsync();

            return Results.Ok(motoristas);
        }).RequireAuthorization("Operacional");

        group.MapGet("/{id:int}", async (int id, AppDbContext context) =>
        {
            var motorista = await context.Motoristas
                                .AsNoTracking()
                                .Where(v => v.Id == id)
                                .Select(v => new MotoristaDetalheResponse(
                                    v.Id,
                                    v.UsuarioId,
                                    v.Cpf,
                                    v.NumeroCnh,
                                    v.CategoriaCnh,
                                    v.ValidadeCnh))
                                .FirstOrDefaultAsync();

            return motorista is null ? Results.NotFound() : Results.Ok(motorista);
        }).WithName("ObterMotoristaPorId").RequireAuthorization("Operacional");

        group.MapPost("/", async (CriarMotoristaRequest request, AppDbContext context) =>
        {
            if (string.IsNullOrWhiteSpace(request.Cpf))
                return Results.BadRequest(new { mensagem = $"Cpf inválido: {request.Cpf}." });

            if (!await context.Usuarios.AnyAsync(u => u.Id == request.UsuarioId))
                return Results.NotFound(new { mensagem = $"Não há usuário corresponde ao Id informado: {request.UsuarioId}." });

            if (await context.Motoristas.AnyAsync(m => m.UsuarioId == request.UsuarioId))
                return Results.Conflict(new { mensagem = $"Não é possível cadastrar o usuário como motorista: {request.UsuarioId}." });

            var cpfNormalizado = request.Cpf.Trim();
            var cpfExiste = await context.Motoristas.AnyAsync(m => m.Cpf == cpfNormalizado);
            if (cpfExiste)
                return Results.Conflict(new { mensagem = $"Cpf já cadastrado: {cpfNormalizado}." });

            var motorista = new Motorista(
                request.UsuarioId,
                cpfNormalizado,
                request.NumeroCnh,
                request.CategoriaCnh,
                request.ValidadeCnh
                );

            context.Motoristas.Add(motorista);
            await context.SaveChangesAsync();

            var response = new MotoristaDetalheResponse(
                motorista.Id, motorista.UsuarioId, motorista.Cpf, motorista.NumeroCnh,
                motorista.CategoriaCnh, motorista.ValidadeCnh);

            return Results.CreatedAtRoute("ObterMotoristaPorId", new { id = motorista.Id }, response);
        }).RequireAuthorization("ApenasGestor");

        group.MapPatch("/{id:int}/cnh", async (int id, AtualizarCnhRequest request, AppDbContext context) =>
        {
            var motorista = await context.Motoristas.FirstOrDefaultAsync(m => m.Id == id);
            if (motorista is null)
                return Results.NotFound();

            motorista.AtualizarCnh(request.ValidadeCnh, request.CategoriaCnh);

            await context.SaveChangesAsync();

            return Results.Ok();
        }).RequireAuthorization("Operacional");
    }
}