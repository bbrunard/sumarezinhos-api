using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdocaoAnimais.Application.DTOs.Adocao
{
    public class CriarAdocaoDto
    {
        public Guid AnimalId { get; set; }
        public string Motivacao { get; set; } = string.Empty;
    }
}