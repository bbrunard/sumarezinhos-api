using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AdocaoAnimais.Domain.Entities;


namespace AdocaoAnimais.Infrastructure.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Nome).IsRequired().HasMaxLength(150);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(200);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.SenhaHash).IsRequired();
            builder.Property(u => u.Telefone).HasMaxLength(20);
            builder.Property(u => u.Cidade).HasMaxLength(100);
            builder.Property(u => u.Tipo).HasConversion<string>();
    
            builder.HasMany(u => u.AnimaisCadastrados)
                .WithOne(a => a.Usuario)
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
    
            builder.HasMany(u => u.SolicitacoesDeAdocao)
                .WithOne(a => a.Adotante)
                .HasForeignKey(a => a.AdotanteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}