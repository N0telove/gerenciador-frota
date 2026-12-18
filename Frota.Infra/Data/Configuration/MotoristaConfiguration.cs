using Frota.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Infra.Data.Configuration;

public class MotoristaConfiguration : IEntityTypeConfiguration<Motorista>
{
    public void Configure(EntityTypeBuilder<Motorista> builder)
    {
        builder.ToTable("Motoristas");

        builder.HasOne<Usuario>()
                .WithOne()
                .HasForeignKey<Motorista>(m => m.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.ValidadeCnh);
        builder.HasIndex(m => m.NumeroCnh).IsUnique();
        builder.HasIndex(m => m.Cpf).IsUnique();


    }
}
