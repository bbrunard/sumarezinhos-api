using Microsoft.EntityFrameworkCore;
using AdocaoAnimais.Domain.Entities;
using AdocaoAnimais.Domain.Enums;
using AdocaoAnimais.Domain.Interfaces;
using AdocaoAnimais.Infrastructure.Data;

namespace AdocaoAnimais.Infrastructure.Repositories
{
    public class AnimalRepository : IAnimalRepository
    {
        private readonly ApplicationDbContext _ctx;
    
        public AnimalRepository(ApplicationDbContext ctx) => _ctx = ctx;
    
        public async Task<Animal?> ObterPorIdAsync(Guid id) =>
            await _ctx.Animais
                .Include(a => a.Usuario)
                .Include(a => a.Adocoes)
                .FirstOrDefaultAsync(a => a.Id == id);
    
        public async Task<IEnumerable<Animal>> ListarTodosAsync() =>
            await _ctx.Animais
                .Include(a => a.Usuario)
                .OrderByDescending(a => a.CriadoEm)
                .ToListAsync();
    
        public async Task<IEnumerable<Animal>> ListarDisponiveisAsync() =>
            await _ctx.Animais
                .Include(a => a.Usuario)
                .Where(a => a.Status == StatusAnimal.Disponivel)
                .OrderByDescending(a => a.CriadoEm)
                .ToListAsync();
    
        public async Task<IEnumerable<Animal>> ListarPorUsuarioAsync(Guid usuarioId) =>
            await _ctx.Animais
                .Include(a => a.Usuario)
                .Where(a => a.UsuarioId == usuarioId)
                .OrderByDescending(a => a.CriadoEm)
                .ToListAsync();
    
        public async Task<IEnumerable<Animal>> FiltrarAsync(EspecieAnimal? especie, PorteAnimal? porte, string? sexo)
        {
            var query = _ctx.Animais.Include(a => a.Usuario).AsQueryable();
    
            if (especie.HasValue) query = query.Where(a => a.Especie == especie.Value);
            if (porte.HasValue)   query = query.Where(a => a.Porte == porte.Value);
            if (!string.IsNullOrEmpty(sexo)) query = query.Where(a => a.Sexo == sexo);
    
            query = query.Where(a => a.Status == StatusAnimal.Disponivel);
    
            return await query.OrderByDescending(a => a.CriadoEm).ToListAsync();
        }
    
        public async Task AdicionarAsync(Animal animal) => await _ctx.Animais.AddAsync(animal);
    
        public Task AtualizarAsync(Animal animal)
        {
            _ctx.Animais.Update(animal);
            return Task.CompletedTask;
        }
    
        public Task RemoverAsync(Animal animal)
        {
            _ctx.Animais.Remove(animal);
            return Task.CompletedTask;
        }
    }
}