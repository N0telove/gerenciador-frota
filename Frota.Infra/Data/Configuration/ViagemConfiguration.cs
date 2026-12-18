using Frota.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Infra.Data.Configuration;

public class ViagemConfiguration : IEntityTypeConfiguration<Viagem>
{
    public void Configure(EntityTypeBuilder<Viagem> builder)
    {
        builder.ToTable("Viagens", v =>
        {
            v.HasCheckConstraint("CK_Viagem_KmFim_KmInicio", "KmFim IS NULL OR KmFim >= KmInicio");
        });

        builder.HasIndex(v => v.Idveiculo);
        builder.HasIndex(v => v.IdMotorista);


        builder.HasOne(v => v.Motorista)
                .WithMany()
                .HasForeignKey(v => v.IdMotorista)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Viagens_Motorista");

        builder.HasOne(v => v.Veiculo)
                .WithMany()
                .HasForeignKey(v => v.Idveiculo)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Viagens_Veiculo");

        builder.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(v => v.IdOperadorEntrada)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Viagens_OperadorEntrada");

        builder.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(v => v.IdOperadorSaida)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Viagens_OperadorSaida");
    }
}
