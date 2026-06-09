using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.Enums;

namespace AdocaoAnimais.Application.DTOs.Adocao
{
    public class ResponderAdocaoDto
    {
        public StatusAdocao Status { get; set; }
        public string? MensagemResposta { get; set; }
    }
}