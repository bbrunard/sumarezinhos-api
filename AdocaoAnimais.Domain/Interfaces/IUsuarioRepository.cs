using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Entities;

namespace AdocaoAnimais.Domain.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObterPorIdAsync(Guid id);
        Task<Usuario?> ObterPorEmailAsync(string email);
        Task<IEnumerable<Usuario>> ListarTodosAsync();
        Task AdicionarAsync(Usuario usuario);
        Task AtualizarAsync(Usuario usuario);
    }
}