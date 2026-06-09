using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Animais.Commands
{
    public record RemoverAnimalCommand(Guid Id, Guid UsuarioId) : IRequest<ApiResponse<bool>>;
 
    public class RemoverAnimalCommandHandler : IRequestHandler<RemoverAnimalCommand, ApiResponse<bool>>
    {
        private readonly IUnitOfWork _uow;
    
        public RemoverAnimalCommandHandler(IUnitOfWork uow) => _uow = uow;
    
        public async Task<ApiResponse<bool>> Handle(RemoverAnimalCommand request, CancellationToken ct)
        {
            var animal = await _uow.Animais.ObterPorIdAsync(request.Id);
            if (animal is null)
                return ApiResponse<bool>.Falha("Animal não encontrado.");
    
            if (animal.UsuarioId != request.UsuarioId)
                return ApiResponse<bool>.Falha("Você não tem permissão para remover este animal.");
    
            await _uow.Animais.RemoverAsync(animal);
            await _uow.SalvarAsync();
            return ApiResponse<bool>.Ok(true, "Animal removido com sucesso.");
        }
    }
}