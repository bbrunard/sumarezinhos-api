using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AdocaoAnimais.Domain.Entities;

namespace AdocaoAnimais.Infrastructure.Configurations
{
    public class AdocaoConfiguration : IEntityTypeConfiguration<Adocao>
    {
        public void Configure(EntityTypeBuilder<Adocao> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Motivacao).IsRequired().HasMaxLength(500);
            builder.Property(a => a.MensagemResposta).HasMaxLength(500);
            builder.Property(a => a.Status).HasConversion<string>();
    
            builder.HasOne(a => a.Animal)
                .WithMany(an => an.Adocoes)
                .HasForeignKey(a => a.AnimalId)
                .OnDelete(DeleteBehavior.Restrict);
    
            builder.HasOne(a => a.Adotante)
                .WithMany(u => u.SolicitacoesDeAdocao)
                .HasForeignKey(a => a.AdotanteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}