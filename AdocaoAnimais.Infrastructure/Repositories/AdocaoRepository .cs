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
    public class AdocaoRepository : IAdocaoRepository
    {
        private readonly ApplicationDbContext _ctx;
    
        public AdocaoRepository(ApplicationDbContext ctx) => _ctx = ctx;
    
        public async Task<Adocao?> ObterPorIdAsync(Guid id) =>
            await _ctx.Adocoes
                .Include(a => a.Animal).ThenInclude(an => an.Usuario)
                .Include(a => a.Adotante)
                .FirstOrDefaultAsync(a => a.Id == id);
    
        public async Task<IEnumerable<Adocao>> ListarPorAdotanteAsync(Guid adotanteId) =>
            await _ctx.Adocoes
                .Include(a => a.Animal)
                .Include(a => a.Adotante)
                .Where(a => a.AdotanteId == adotanteId)
                .OrderByDescending(a => a.CriadoEm)
                .ToListAsync();
    
        public async Task<IEnumerable<Adocao>> ListarPorAnimalAsync(Guid animalId) =>
            await _ctx.Adocoes
                .Include(a => a.Animal)
                .Include(a => a.Adotante)
                .Where(a => a.AnimalId == animalId)
                .OrderByDescending(a => a.CriadoEm)
                .ToListAsync();
    
        public async Task<IEnumerable<Adocao>> ListarPorProtetorAsync(Guid protetorId) =>
            await _ctx.Adocoes
                .Include(a => a.Animal)
                .Include(a => a.Adotante)
                .Where(a => a.Animal.UsuarioId == protetorId)
                .OrderByDescending(a => a.CriadoEm)
                .ToListAsync();
    
        public async Task AdicionarAsync(Adocao adocao) => await _ctx.Adocoes.AddAsync(adocao);
    
        public Task AtualizarAsync(Adocao adocao)
        {
            _ctx.Adocoes.Update(adocao);
            return Task.CompletedTask;
        }
    }
}