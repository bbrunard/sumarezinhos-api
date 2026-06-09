using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Enums;

namespace AdocaoAnimais.Application.DTOs.Animal
{
    public class CriarAnimalDto
    {
        public string Nome { get; set; } = string.Empty;
        public EspecieAnimal Especie { get; set; }
        public PorteAnimal Porte { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public int IdadeMeses { get; set; }
        public bool Castrado { get; set; }
        public bool Vacinado { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
    }
}