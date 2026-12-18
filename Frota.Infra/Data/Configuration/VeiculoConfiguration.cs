using Frota.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Infra.Data.Configuration;

public class VeiculoConfiguration : IEntityTypeConfiguration<Veiculo>
{
    public void Configure(EntityTypeBuilder<Veiculo> builder)
    {
        builder.ToTable("Veiculos");

        builder.Property(v => v.Placa).HasMaxLength(10).HasColumnType("NVARCHAR(10)");

        builder.HasIndex(v => v.Placa).IsUnique();
    }
}
