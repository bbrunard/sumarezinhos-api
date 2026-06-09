using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Enums;

namespace AdocaoAnimais.Domain.Entities
{
    public class Adocao : BaseEntity
    {
        public string Motivacao { get; set; } = string.Empty;
        public StatusAdocao Status { get; set; } = StatusAdocao.Pendente;
        public string? MensagemResposta { get; set; }
        public DateTime? DataResposta { get; set; }

        public Guid AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;

        public Guid AdotanteId { get; set; }
        public Usuario Adotante { get; set; } = null!;
    }
}
