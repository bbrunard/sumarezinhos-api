using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Enums;

namespace AdocaoAnimais.Domain.Entities
{
    public class Usuario : BaseEntity
    {
        public string Nome {get; set;} = string.Empty;
        public string Email {get; set;} = string.Empty;
        public string SenhaHash {get; set;} = string.Empty;
        public string Telefone {get; set;} = string.Empty;
        public string Cidade {get; set;} = string.Empty;
        public TipoUsuario Tipo {get; set;} 
        public bool Ativo {get; set;} = true;

        public ICollection<Animal> AnimaisCadastrados { get; set; } = new List<Animal>();
        public ICollection<Adocao> SolicitacoesDeAdocao { get; set; } = new List<Adocao>();
    }
}