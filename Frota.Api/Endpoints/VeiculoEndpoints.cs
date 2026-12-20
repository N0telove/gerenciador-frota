using Frota.Api.Dtos;
using Frota.Domain.Models;
using Frota.Infra.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Frota.Api.Endpoints;

public static class VeiculoEndpoints
{
    public static void MapVeiculoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/veiculos")
                        .WithTags("Veiculos");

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

        });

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
        }).WithName("ObterVeiculoPorId");


        group.MapPost("/", async (CriarVeiculoRequest request, AppDbContext context) =>
        {
            var placaExiste = await context.Veiculos.AnyAsync(v => v.Placa == request.Placa);
            if (placaExiste)
                return Results.Conflict(new { mensagem = $"Já existe um veículo com a placa: {request.Placa}." });
            try
            {
                var veiculo = new Veiculo(
                            nome: request.Nome,
                            placa: request.Placa,
                            modelo: request.Modelo,
                            ano: request.Ano,
                            quantidadeCarga: request.QuantidadeCarga,
                            kmAtual: request.KmUltimaManutencao ?? request.KmAtual,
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
            }
            catch(ArgumentException ex)
            {
                return Results.BadRequest(new { mensagem = ex.Message });
            }
            catch(InvalidOperationException ex)
            {
                return Results.Conflict(new { mensagem = ex.Message });
            }
            
        });
    }


}
