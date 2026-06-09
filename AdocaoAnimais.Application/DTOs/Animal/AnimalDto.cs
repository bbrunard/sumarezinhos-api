using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Enums;

namespace AdocaoAnimais.Application.DTOs.Animal
{
    public class AnimalDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public string Porte { get; set; } = string.Empty;
        public string Sexo { get; set; } = string.Empty;
        public int IdadeMeses { get; set; }
        public bool Castrado { get; set; }
        public bool Vacinado { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
        public Guid UsuarioId { get; set; }
        public string NomeProtetor { get; set; } = string.Empty;
        public string TelefoneProtetor { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; }
    }
}