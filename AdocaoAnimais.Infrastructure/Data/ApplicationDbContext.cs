using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using AdocaoAnimais.Infrastructure.Configurations;

namespace AdocaoAnimais.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
 
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Animal> Animais => Set<Animal>();
        public DbSet<Adocao> Adocoes => Set<Adocao>();
 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
            modelBuilder.ApplyConfiguration(new AnimalConfiguration());
            modelBuilder.ApplyConfiguration(new AdocaoConfiguration());
        }
    }
}