using Frota.Api.Dtos;
using Frota.Domain.Models;
using Frota.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Frota.Api.Endpoints;

public static class VeiculoEndpoints
{
    public static void MapVeiculoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/veiculos")
                        .WithTags("Veiculos").RequireAuthorization();

        group.MapGet("/", async (AppDbContext context) =>
        {
            var veiculos = await context.Veiculos
                            .AsNoTracking()
                            .Select(v => new VeiculoResumoResponse(
                                            v.Id,
                                            v.Placa,
                                            v.Modelo,
                                            v.QuilometragemAtual,
                                            v.Estado))
                            .ToListAsync();

            return Results.Ok(veiculos);

        }).RequireAuthorization("Operacional");

        group.MapGet("/{id:int}", async (int id, AppDbContext context) =>
        {
            var veiculo = await context.Veiculos
                            .AsNoTracking()
                            .Where(v => v.Id == id)
                            .Select(v => new VeiculoDetalheResponse(v.Id,
                                            v.Placa, v.Nome, v.Modelo, v.Ano,
                                            v.CapacidadeCarga, v.QuilometragemAtual,
                                            v.QuilometragemUltimaManutencao, v.AnoIpva, v.Estado))
                            .FirstOrDefaultAsync();

            return veiculo is null ? Results.NotFound() : Results.Ok(veiculo);
        }).WithName("ObterVeiculoPorId").RequireAuthorization("Operacional");


        group.MapPost("/", async (CriarVeiculoRequest request, AppDbContext context) =>
        {
            if (string.IsNullOrWhiteSpace(request.Placa))
                return Results.BadRequest(new { mensagem = $"Placa inválida: {request.Placa}." });

            var placaNormalizada = request.Placa.Trim().ToUpperInvariant();
            var placaExiste = await context.Veiculos.AnyAsync(v => v.Placa == placaNormalizada);
            if (placaExiste)
                return Results.Conflict(new { mensagem = $"Já existe um veículo com a placa: {placaNormalizada}." });

            var veiculo = new Veiculo(
                        nome: request.Nome,
                        placa: placaNormalizada,
                        modelo: request.Modelo,
                        ano: request.Ano,
                        quantidadeCarga: request.QuantidadeCarga,
                        kmAtual: request.KmAtual,
                        kmUltimaManutencao: request.KmUltimaManutencao,
                        anoIpva: request.AnoIpva);

            context.Veiculos.Add(veiculo);
            await context.SaveChangesAsync();

            var response = new VeiculoDetalheResponse(
                veiculo.Id,
                veiculo.Placa,
                veiculo.Nome,
                veiculo.Modelo,
                veiculo.Ano,
                veiculo.CapacidadeCarga,
                veiculo.QuilometragemAtual,
                veiculo.QuilometragemUltimaManutencao,
                veiculo.AnoIpva,
                veiculo.Estado);

            return Results.CreatedAtRoute("ObterVeiculoPorId", new { id = veiculo.Id }, response);

        }).RequireAuthorization("ApenasGestor");

        group.MapPost("/{id:int}/manutencao", async (int id, AppDbContext dbContext) =>
        {

            var veiculo = await dbContext.Veiculos.FirstOrDefaultAsync(v => v.Id == id);
            if (veiculo is null)
                return Results.NotFound();

            veiculo.RegistrarManutencao();

            await dbContext.SaveChangesAsync();
            return Results.Ok();

        }).RequireAuthorization("Operacional");

        group.MapPost("/{id:int}/disponibilizar", async (int id, AppDbContext dbContext) =>
        {
            var veiculo = await dbContext.Veiculos.FirstOrDefaultAsync(v => v.Id == id);
            if (veiculo is null)
                return Results.NotFound();

            veiculo.DisponibilizarVeiculo();

            await dbContext.SaveChangesAsync();
            return Results.Ok();

        }).RequireAuthorization("Operacional");
    }
}
