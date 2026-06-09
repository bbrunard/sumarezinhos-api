using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Entities;

namespace AdocaoAnimais.Domain.Interfaces
{
    public interface IAdocaoRepository
    {
        Task<Adocao?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Adocao>> ListarPorAdotanteAsync(Guid adotanteId);
        Task<IEnumerable<Adocao>> ListarPorAnimalAsync(Guid animalId);
        Task<IEnumerable<Adocao>> ListarPorProtetorAsync(Guid protetorId);
        Task AdicionarAsync(Adocao adocao);
        Task AtualizarAsync(Adocao adocao);
    }
}