using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdocaoAnimais.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IAnimalRepository Animais { get; }
        IUsuarioRepository Usuarios { get; }
        IAdocaoRepository Adocoes { get; }
        Task<int> SalvarAsync();
    }
}