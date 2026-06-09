using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using AdocaoAnimais.Application.DTOs.Adocao;

namespace AdocaoAnimais.Application.Validators
{
    public class CriarAdocaoValidator : AbstractValidator<CriarAdocaoDto>
    {
        public CriarAdocaoValidator()
        {
            RuleFor(x => x.AnimalId)
                .NotEmpty().WithMessage("O animal é obrigatório.");
    
            RuleFor(x => x.Motivacao)
                .NotEmpty().WithMessage("A motivação é obrigatória.")
                .MinimumLength(20).WithMessage("Descreva melhor sua motivação (mínimo 20 caracteres).")
                .MaximumLength(500).WithMessage("A motivação deve ter no máximo 500 caracteres.");
        }
    }
}