using Frota.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Infra.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) : DbContext(dbContextOptions)
{
    public DbSet<Abastecimento> Abastecimentos => Set<Abastecimento>();
    public DbSet<AbastecimentoEstorno> AbastecimentosEstornos => Set<AbastecimentoEstorno>();
    public DbSet<Motorista> Motoristas => Set<Motorista>();
    public DbSet<Ocorrencia> Ocorrencias => Set<Ocorrencia>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<Viagem> Viagens => Set<Viagem>();
    public DbSet<ViagemEstorno> ViagensEstornos => Set<ViagemEstorno>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }


    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<decimal>().HavePrecision(10, 2);

        configurationBuilder.Properties<string>().HaveMaxLength(150);
        // .AreUnicode(false) -> usa VARCHAR ao invés de NVARCHAR (se configurar como false).
    }


}
