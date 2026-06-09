using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Interfaces;
using AdocaoAnimais.Infrastructure.Data;

namespace AdocaoAnimais.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _ctx;
    
        public IAnimalRepository Animais { get; }
        public IUsuarioRepository Usuarios { get; }
        public IAdocaoRepository Adocoes { get; }
    
        public UnitOfWork(ApplicationDbContext ctx)
        {
            _ctx = ctx;
            Animais  = new AnimalRepository(ctx);
            Usuarios = new UsuarioRepository(ctx);
            Adocoes  = new AdocaoRepository(ctx);
        }
    
        public async Task<int> SalvarAsync() => await _ctx.SaveChangesAsync();
    
        public void Dispose() => _ctx.Dispose();
    }
}