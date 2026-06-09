using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AdocaoAnimais.Domain.Entities;
using AdocaoAnimais.Domain.Interfaces;
using AdocaoAnimais.Infrastructure.Data;

namespace AdocaoAnimais.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ApplicationDbContext _ctx;
    
        public UsuarioRepository(ApplicationDbContext ctx) => _ctx = ctx;
    
        public async Task<Usuario?> ObterPorIdAsync(Guid id) =>
            await _ctx.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
    
        public async Task<Usuario?> ObterPorEmailAsync(string email) =>
            await _ctx.Usuarios.FirstOrDefaultAsync(u => u.Email == email.ToLower());
    
        public async Task<IEnumerable<Usuario>> ListarTodosAsync() =>
            await _ctx.Usuarios.OrderBy(u => u.Nome).ToListAsync();
    
        public async Task AdicionarAsync(Usuario usuario)
        {
            usuario.Email = usuario.Email.ToLower();
            await _ctx.Usuarios.AddAsync(usuario);
        }
    
        public Task AtualizarAsync(Usuario usuario)
        {
            _ctx.Usuarios.Update(usuario);
            return Task.CompletedTask;
        }
    }
}