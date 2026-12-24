using Frota.Api.Dtos;
using Frota.Domain.Models;
using Frota.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Frota.Api.Endpoints;

public static class ViagemEndpoints
{
    public static void MapViagemEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/viagens")
            .WithTags("Viagens").RequireAuthorization();

        group.MapGet("/", async (AppDbContext context) =>
        {
            var viagens = await context.Viagens
            .AsNoTracking()
            .Select(v => new ViagemResumoResponse(
                v.Id,
                v.KmInicial,
                v.KmFinal,
                v.HorarioSaida,
                v.HorarioRetorno,
                v.Resultado))
            .ToListAsync();

            return Results.Ok(viagens);
        }).RequireAuthorization("Operacional");

        group.MapGet("/{id:int}", async (int id, AppDbContext context) =>
        {
            var viagem = await context.Viagens
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(v => new ViagemDetalheResponse(
                v.Id,
                v.IdVeiculo,
                v.IdMotorista,
                v.IdOperadorEntrada,
                v.IdOperadorSaida,
                v.KmInicial,
                v.KmFinal,
                v.HorarioSaida,
                v.HorarioRetorno,
                v.Resultado,
                v.Ocorrencias))
            .FirstOrDefaultAsync();

            return viagem is null ? Results.NotFound() : Results.Ok(viagem);
        }).WithName("ObterViagemPorId").RequireAuthorization("Operacional");

        group.MapPost("/", async (CriarViagemRequest request, AppDbContext context) =>
        {
        if (!await context.Veiculos.AnyAsync(v => v.Id == request.VeiculoId))
            return Results.BadRequest(new { mensagem = $"Veículo não existe em nosso registro: {request.VeiculoId}." });
        if (!await context.Motoristas.AnyAsync(m => m.Id == request.MotoristaId))
            return Results.BadRequest(new { mensagem = $"Motorista não existe em nosso registro: {request.MotoristaId}." });

        var viagem = new Viagem(
            request.VeiculoId,
            request.MotoristaId,
            request.OperadorSaidaId,
            request.KmInicial
            );

        context.Viagens.Add(viagem);
        await context.SaveChangesAsync();

        var response = new ViagemDetalheResponse(
            viagem.Id,
            viagem.IdVeiculo,
            viagem.IdMotorista,
            viagem.IdOperadorEntrada,
            viagem.IdOperadorSaida,
            viagem.KmInicial,
            viagem.KmFinal,
            viagem.HorarioSaida,
            viagem.HorarioRetorno,
            viagem.Resultado,
            viagem.Ocorrencias);

            return Results.CreatedAtRoute("ObterViagemPorId", new { id = viagem.Id }, response);
        }).RequireAuthorization("Operacional");

        // rotas de estado

        group.MapPost("/{id:int}/validarViagem", async (int id, FinalizarViagem request, AppDbContext context) =>
        {
            var viagem = await context.Viagens.FirstOrDefaultAsync(v => v.Id == id);
            if (viagem is null)
                return Results.NotFound(new { mensagem = $"Viagem {id} não encontrada." });
            var veiculo = await context.Veiculos.FirstOrDefaultAsync(v => v.Id == viagem.IdVeiculo);
            if (veiculo is null)
                return Results.NotFound(new { mensagem = $"Veiculo {viagem.IdVeiculo} não encontrada." });

            viagem.ValidarViagem(request.IdOperadorRetorno, request.KmFinal);

            await context.SaveChangesAsync();

            return Results.Ok();
        }).RequireAuthorization("Operacional");

        group.MapPost("/{id:int}/cancelar", async (int id, FinalizarViagem request, AppDbContext context) =>
        {
            var viagem = await context.Viagens.FirstOrDefaultAsync(v => v.Id == id);
            if (viagem is null)
                return Results.NotFound(new { mensagem = $"Viagem {id} não encontrada." });
            var veiculo = await context.Veiculos.FirstOrDefaultAsync(v => v.Id == viagem.IdVeiculo);
            if (veiculo is null)
                return Results.NotFound(new { mensagem = $"Veiculo {viagem.IdVeiculo} não encontrada." });

            viagem.CancelarViagem(request.IdOperadorRetorno, request.KmFinal);

            await context.SaveChangesAsync();

            return Results.Ok();
        }).RequireAuthorization("ApenasGestor");

        // Ocorrencia

        group.MapGet("/ocorrencia", async (AppDbContext context) =>
        {
            var ocorrencias = await context.Ocorrencias
            .AsNoTracking()
            .Select(o => new OcorrenciaResumoResponse(
                o.Id,
                o.Descricao,
                o.DataHora))
            .ToListAsync();

            return Results.Ok(ocorrencias);
        }).RequireAuthorization("Operacional");

        group.MapGet("/ocorrencia/{id:int}", async (int id, AppDbContext context) =>
        {
            var ocorrencia = await context.Ocorrencias
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new OcorrenciaDetalheResponse(
                o.Id,
                o.IdViagem,
                o.Descricao,
                o.DataHora))
            .FirstOrDefaultAsync();

            return ocorrencia is null ? Results.NotFound() : Results.Ok(ocorrencia);
        }).WithName("ObterOcorrenciaPorId").RequireAuthorization("Operacional");

        group.MapPost("/ocorrencia", async (CriarOcorrenciaRequest request, AppDbContext context) =>
        {
            var viagem = await context.Viagens.FirstOrDefaultAsync(v => v.Id == request.IdViagem);
            if (viagem is null)
                return Results.NotFound();

            var ocorrencia = new Ocorrencia(
                request.IdViagem,
                request.Descricao);

            context.Ocorrencias.Add(ocorrencia);
            viagem.Ocorrencias.Add(ocorrencia);

            await context.SaveChangesAsync();

            var response = new OcorrenciaDetalheResponse(
                ocorrencia.Id,
                ocorrencia.IdViagem,
                ocorrencia.Descricao,
                ocorrencia.DataHora);

            return Results.CreatedAtRoute("ObterOcorrenciaPorId", new { Id = ocorrencia.Id }, response);
        });

        // Estornos

        group.MapGet("/estornos", async (AppDbContext context) =>
        {
            var viagensEstornos = await context.ViagensEstornos
            .AsNoTracking()
            .Select(ae => new ViagemEstornoResumoResponse(
                ae.Id,
                ae.DataHora,
                ae.Justificativa))
            .ToListAsync();

            return Results.Ok(viagensEstornos);
        }).RequireAuthorization("Operacional");

        group.MapGet("/estornos/{id:int}", async (int id, AppDbContext context) =>
        {
            var viagemEstorno = await context.ViagensEstornos
                                .AsNoTracking()
                                .Where(ae => ae.Id == id)
                                .Select(ae => new ViagemEstornoDetalheResponse(
                                    ae.Id,
                                    ae.IdViagem,
                                    ae.IdGestor,
                                    ae.DataHora,
                                    ae.Justificativa))
                                .FirstOrDefaultAsync();

            return viagemEstorno is null ? Results.NotFound() : Results.Ok(viagemEstorno);
        }).WithName("ObterViagemEstornoPorId").RequireAuthorization("Operacional");

        group.MapPost("/estornos", async (CriarViagemEstornoRequest request, AppDbContext context) =>
        {
            var viagem = await context.Viagens.FirstOrDefaultAsync(v => v.Id == request.ViagemId);
            if (viagem is null)
                return Results.NotFound(new { mensagem = $"Viagem {request.ViagemId} não encontrada." });
            var veiculo = await context.Veiculos.FirstOrDefaultAsync(v => v.Id == viagem.IdVeiculo);
            if (veiculo is null)
                return Results.NotFound(new { mensagem = $"Veiculo {viagem.IdVeiculo} não encontrada." });

            var viagemEstorno = new ViagemEstorno(
                request.ViagemId,
                request.GestorId,
                request.Justificativa
                );

            viagem.EstornarViagem();

            context.ViagensEstornos.Add(viagemEstorno);
            await context.SaveChangesAsync();

            var response = new ViagemEstornoDetalheResponse(
                viagemEstorno.Id,
                viagemEstorno.IdViagem,
                viagemEstorno.IdGestor,
                viagemEstorno.DataHora,
                viagemEstorno.Justificativa);

            return Results.CreatedAtRoute("ObterViagemEstornoPorId", new { id = viagemEstorno.Id }, response);
        }).RequireAuthorization("ApenasGestor");

    }
}