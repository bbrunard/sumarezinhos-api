using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdocaoAnimais.Application.DTOs.Adocao
{
    public class AdocaoDto
    {
        public Guid Id { get; set; }
        public string Motivacao { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? MensagemResposta { get; set; }
        public DateTime? DataResposta { get; set; }
        public Guid AnimalId { get; set; }
        public string NomeAnimal { get; set; } = string.Empty;
        public string? FotoAnimal { get; set; }
        public Guid AdotanteId { get; set; }
        public string NomeAdotante { get; set; } = string.Empty;
        public string TelefoneAdotante { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
    }
}