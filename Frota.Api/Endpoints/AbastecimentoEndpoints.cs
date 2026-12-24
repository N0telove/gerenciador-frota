using Frota.Api.Dtos;
using Frota.Domain.Models;
using Frota.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Frota.Api.Endpoints;

public static class AbastecimentoEndpoints
{
    public static void MapAbastecimentoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/abastecimentos")
            .WithTags("Abastecimentos").RequireAuthorization();

        group.MapGet("/", async (AppDbContext context) =>
        {
            var abastecimentos = await context.Abastecimentos
            .AsNoTracking()
            .Select(a => new AbastecimentoResumoResponse(
                a.Id,
                a.QuantidadeLitros,
                a.ValorTotal,
                a.OdometroKm))
            .ToListAsync();

            return Results.Ok(abastecimentos);
        }).RequireAuthorization("Operacional");

        group.MapGet("/{id:int}", async (int id, AppDbContext context) =>
        {
            var abastecimento = await context.Abastecimentos
                                .AsNoTracking()
                                .Where(a => a.Id == id)
                                .Select(a => new AbastecimentoDetalheResponse(
                                    a.Id,
                                    a.IdVeiculo,
                                    a.IdMotorista,
                                    a.QuantidadeLitros,
                                    a.ValorTotal,
                                    a.DataHora,
                                    a.OdometroKm))
                                .FirstOrDefaultAsync();

            return abastecimento is null ? Results.NotFound() : Results.Ok(abastecimento);
        }).WithName("ObterAbastecimentoPorId").RequireAuthorization("Operacional");

        group.MapPost("/", async (CriarAbastecimentoRequest request, AppDbContext context) =>
        {
            if (!await context.Motoristas.AnyAsync(m => m.Id == request.MotoristaId))
                return Results.BadRequest(new { mensagem = $"Motorista não existe em nosso registro: {request.MotoristaId}." });
            if (!await context.Veiculos.AnyAsync(m => m.Id == request.VeiculoId))
                return Results.BadRequest(new { mensagem = $"Veículo não existe em nosso registro: {request.VeiculoId}." });

            var abastecimento = new Abastecimento(
                request.VeiculoId,
                request.MotoristaId,
                request.QuantidadeLitros,
                request.ValorTotal,
                request.OdometroKm
                );

            context.Abastecimentos.Add(abastecimento);
            await context.SaveChangesAsync();

            var response = new AbastecimentoDetalheResponse(
                abastecimento.Id,
                abastecimento.IdVeiculo,
                abastecimento.IdMotorista,
                abastecimento.QuantidadeLitros,
                abastecimento.ValorTotal,
                abastecimento.DataHora,
                abastecimento.OdometroKm);

            return Results.CreatedAtRoute("ObterAbastecimentoPorId", new { id = abastecimento.Id }, response);
        });

        group.MapGet("/estornos", async (AppDbContext context) =>
        {
            var abastecimentosEstornos = await context.AbastecimentosEstornos
            .AsNoTracking()
            .Select(ae => new AbastecimentoEstornoResumoResponse(
                ae.Id,
                ae.DataHora,
                ae.Justificativa))
            .ToListAsync();

            return Results.Ok(abastecimentosEstornos);
        }).RequireAuthorization("Operacional");

        group.MapGet("/estornos/{id:int}", async (int id, AppDbContext context) =>
        {
            var abastecimentoEstornos = await context.AbastecimentosEstornos
                                .AsNoTracking()
                                .Where(ae => ae.Id == id)
                                .Select(ae => new AbastecimentoEstornoDetalheResponse(
                                    ae.Id,
                                    ae.IdAbastecimento,
                                    ae.IdGestor,
                                    ae.DataHora,
                                    ae.Justificativa))
                                .FirstOrDefaultAsync();

            return abastecimentoEstornos is null ? Results.NotFound() : Results.Ok(abastecimentoEstornos);
        }).WithName("ObterAbastecimentoEstornoPorId").RequireAuthorization("Operacional");

        group.MapPost("/estornos", async (CriarAbastecimentoEstornoRequest request, AppDbContext context) =>
        {
            var abastecimentoEstorno = new AbastecimentoEstorno(
                request.AbastecimentoId,
                request.GestorId,
                request.Justificativa
                );

            context.AbastecimentosEstornos.Add(abastecimentoEstorno);
            await context.SaveChangesAsync();

            var response = new AbastecimentoEstornoDetalheResponse(
                abastecimentoEstorno.Id,
                abastecimentoEstorno.IdAbastecimento,
                abastecimentoEstorno.IdGestor,
                abastecimentoEstorno.DataHora,
                abastecimentoEstorno.Justificativa);

            return Results.CreatedAtRoute("ObterAbastecimentoEstornoPorId", new { id = abastecimentoEstorno.Id }, response);
        }).RequireAuthorization("ApenasGestor");

    }
}