using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using AdocaoAnimais.Application.DTOs.Auth;

namespace AdocaoAnimais.Application.Validators
{
    public class RegistrarUsuarioValidator : AbstractValidator<RegistrarDto>
    {
        public RegistrarUsuarioValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .MaximumLength(150).WithMessage("O nome deve ter no máximo 150 caracteres.");
    
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("O e-mail é obrigatório.")
                .EmailAddress().WithMessage("E-mail inválido.");
    
            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("A senha é obrigatória.")
                .MinimumLength(6).WithMessage("A senha deve ter no mínimo 6 caracteres.");
    
            RuleFor(x => x.Telefone)
                .NotEmpty().WithMessage("O telefone é obrigatório.");
    
            RuleFor(x => x.Cidade)
                .NotEmpty().WithMessage("A cidade é obrigatória.");
    
            RuleFor(x => x.Tipo)
                .IsInEnum().WithMessage("Tipo de usuário inválido.");
        }
    }
}