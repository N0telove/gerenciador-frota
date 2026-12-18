using Frota.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Frota.Infra.Data.Configuration;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.Property(u => u.Perfil)
                .HasConversion<string>()
                .HasMaxLength(30)
                .HasColumnType("NVARCHAR(30)")
                .IsRequired();

        builder.HasIndex(u => u.Login).IsUnique().HasDatabaseName("IX_Usuarios_Login");

        builder.HasAlternateKey(u => new { u.Id, u.Perfil }).HasName("AK_Usuarios_Id_Perfil");

    }
}
