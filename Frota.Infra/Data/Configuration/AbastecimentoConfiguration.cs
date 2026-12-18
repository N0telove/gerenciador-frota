using Frota.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Infra.Data.Configuration;

public class AbastecimentoConfiguration : IEntityTypeConfiguration<Abastecimento>
{
    public void Configure(EntityTypeBuilder<Abastecimento> builder)
    {
        builder.ToTable("Abastecimentos", t =>
        {
            t.HasCheckConstraint("CK_Abastecimentos_Litros_Positivo", "QuantidadeLitros > 0");
            t.HasCheckConstraint("CK_Abastecimentos_Valor_Positivo", "ValorTotal > 0");
            t.HasCheckConstraint("CK_Abastecimentos_Odometro_Positivo", "OdometroKm >= 0");
        });

        builder.HasIndex(a => new { a.IdVeiculo, a.DataHora }).IsUnique().IncludeProperties(a => new
        {
            a.QuantidadeLitros, a.OdometroKm
        });

        builder.HasOne<Veiculo>()
                .WithMany()
                .HasForeignKey(a => a.IdVeiculo)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Motorista>()
                .WithMany()
                .HasForeignKey(a => a.IdMotorista)
                .OnDelete(DeleteBehavior.Restrict);
    }
}
