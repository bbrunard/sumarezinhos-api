using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AdocaoAnimais.Domain.Entities;

namespace AdocaoAnimais.Infrastructure.Configurations
{
    public class AnimalConfiguration : IEntityTypeConfiguration<Animal>
    {
        public void Configure(EntityTypeBuilder<Animal> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Nome).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Sexo).IsRequired().HasMaxLength(1);
            builder.Property(a => a.Descricao).HasMaxLength(1000);
            builder.Property(a => a.FotoUrl).HasMaxLength(500);
            builder.Property(a => a.Especie).HasConversion<string>();
            builder.Property(a => a.Porte).HasConversion<string>();
            builder.Property(a => a.Status).HasConversion<string>();
    
            builder.HasOne(a => a.Usuario)
                .WithMany(u => u.AnimaisCadastrados)
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
    
            builder.HasMany(a => a.Adocoes)
                .WithOne(ad => ad.Animal)
                .HasForeignKey(ad => ad.AnimalId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}