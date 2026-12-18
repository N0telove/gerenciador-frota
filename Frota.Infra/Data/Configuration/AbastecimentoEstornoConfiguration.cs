using Frota.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Infra.Data.Configuration;

public class AbastecimentoEstornoConfiguration : IEntityTypeConfiguration<AbastecimentoEstorno>
{
    public void Configure(EntityTypeBuilder<AbastecimentoEstorno> builder)
    {
        builder.ToTable("AbastecimentosEstornos");

        builder.Property<string>("PerfilGestor")
                .HasMaxLength(30)
                .HasComputedColumnSql("'Gestor'", stored: true);

        builder.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey("IdGestor", "PerfilGestor")
                .HasPrincipalKey(u => new { u.Id, u.Perfil })
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_AbastecimentosEstornos_Usuarios_Gestor");

        builder.HasOne<Abastecimento>()
                .WithOne()
                .HasForeignKey<AbastecimentoEstorno>(ae => ae.IdAbastecimento)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_AbastecimentosEstornos_Abastecimento");

        builder.HasIndex(ae => ae.IdAbastecimento).IsUnique();
                
    }
}
