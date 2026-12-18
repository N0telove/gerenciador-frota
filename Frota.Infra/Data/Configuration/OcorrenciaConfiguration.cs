using Frota.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Infra.Data.Configuration;

public class OcorrenciaConfiguration : IEntityTypeConfiguration<Ocorrencia>
{
    public void Configure(EntityTypeBuilder<Ocorrencia> builder)
    {
        builder.ToTable("Ocorrencias");

        builder.HasOne(c => c.Viagem)
                .WithMany(v => v.Ocorrencias)
                .HasForeignKey(c => c.IdViagem)
                .OnDelete(DeleteBehavior.Restrict);
    }
}
