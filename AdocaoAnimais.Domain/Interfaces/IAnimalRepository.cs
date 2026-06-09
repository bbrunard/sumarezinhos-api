using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Entities;
using AdocaoAnimais.Domain.Enums;

namespace AdocaoAnimais.Domain.Interfaces
{
    public interface IAnimalRepository
    {
        Task<Animal?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Animal>> ListarTodosAsync();
        Task <IEnumerable<Animal>> ListarDisponiveisAsync();
        Task <IEnumerable<Animal>> ListarPorUsuarioAsync(Guid usuarioId);
        Task <IEnumerable<Animal>> FiltrarAsync(EspecieAnimal? especie, PorteAnimal? porte, string? sexo);
        Task AdicionarAsync(Animal animal);
        Task AtualizarAsync(Animal animal);
        Task RemoverAsync(Animal animal);
    }
}