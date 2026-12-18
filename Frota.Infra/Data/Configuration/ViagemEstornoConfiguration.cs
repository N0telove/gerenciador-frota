using Frota.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Infra.Data.Configuration;

public class ViagemEstornoConfiguration : IEntityTypeConfiguration<ViagemEstorno>
{
    public void Configure(EntityTypeBuilder<ViagemEstorno> builder)
    {
        builder.ToTable("ViagensEstornos");

        builder.Property<string>("PerfilGestor")
                .HasMaxLength(30)
                .HasComputedColumnSql("'Gestor'", stored: true);

        builder.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey("IdGestor", "PerfilGestor")
                .HasPrincipalKey(u => new { u.Id, u.Perfil })
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ViagemEstorno_Usuario_Gestor");

        builder.HasOne<Viagem>()
                .WithOne()
                .HasForeignKey<ViagemEstorno>(ve => ve.IdViagem)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ViagensEstornos_Viagem");
    }
}
