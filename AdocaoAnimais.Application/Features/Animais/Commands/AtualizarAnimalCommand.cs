using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Animal;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Animais.Commands
{
    public record AtualizarAnimalCommand(Guid Id, AtualizarAnimalDto Dto, Guid UsuarioId) : IRequest<ApiResponse<AnimalDto>>;
 
    public class AtualizarAnimalCommandHandler : IRequestHandler<AtualizarAnimalCommand, ApiResponse<AnimalDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
    
        public AtualizarAnimalCommandHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }
    
        public async Task<ApiResponse<AnimalDto>> Handle(AtualizarAnimalCommand request, CancellationToken ct)
        {
            var animal = await _uow.Animais.ObterPorIdAsync(request.Id);
            if (animal is null)
                return ApiResponse<AnimalDto>.Falha("Animal não encontrado.");
    
            if (animal.UsuarioId != request.UsuarioId)
                return ApiResponse<AnimalDto>.Falha("Você não tem permissão para editar este animal.");
    
            _mapper.Map(request.Dto, animal);
            animal.AtualizadoEm = DateTime.UtcNow;
    
            await _uow.Animais.AtualizarAsync(animal);
            await _uow.SalvarAsync();
    
            var dto = _mapper.Map<AnimalDto>(animal);
            return ApiResponse<AnimalDto>.Ok(dto, "Animal atualizado com sucesso.");
        }
    }
}