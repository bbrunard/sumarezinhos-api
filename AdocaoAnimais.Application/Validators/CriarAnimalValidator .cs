using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using AdocaoAnimais.Application.DTOs.Animal;

namespace AdocaoAnimais.Application.Validators
{
    public class CriarAnimalValidator : AbstractValidator<CriarAnimalDto>
    {
        public CriarAnimalValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres.");
    
            RuleFor(x => x.Especie)
                .IsInEnum().WithMessage("Espécie inválida.");
    
            RuleFor(x => x.Porte)
                .IsInEnum().WithMessage("Porte inválido.");
    
            RuleFor(x => x.Sexo)
                .NotEmpty().WithMessage("O sexo é obrigatório.")
                .Must(s => s == "M" || s == "F").WithMessage("Sexo deve ser 'M' ou 'F'.");
    
            RuleFor(x => x.IdadeMeses)
                .GreaterThanOrEqualTo(0).WithMessage("A idade não pode ser negativa.");
    
            RuleFor(x => x.Descricao)
                .NotEmpty().WithMessage("A descrição é obrigatória.")
                .MaximumLength(1000).WithMessage("A descrição deve ter no máximo 1000 caracteres.");
        }
    }
}