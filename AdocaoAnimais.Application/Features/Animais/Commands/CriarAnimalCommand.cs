using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Animal;
using AdocaoAnimais.Domain.Entities;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Animais.Commands
{
    public record CriarAnimalCommand(CriarAnimalDto Dto, Guid UsuarioId) : IRequest<ApiResponse<AnimalDto>>;
 
    public class CriarAnimalCommandHandler : IRequestHandler<CriarAnimalCommand, ApiResponse<AnimalDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
    
        public CriarAnimalCommandHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }
    
        public async Task<ApiResponse<AnimalDto>> Handle(CriarAnimalCommand request, CancellationToken ct)
        {
            var animal = _mapper.Map<Animal>(request.Dto);
            animal.UsuarioId = request.UsuarioId;
    
            await _uow.Animais.AdicionarAsync(animal);
            await _uow.SalvarAsync();
    
            var animalSalvo = await _uow.Animais.ObterPorIdAsync(animal.Id);
            var dto = _mapper.Map<AnimalDto>(animalSalvo);
            return ApiResponse<AnimalDto>.Ok(dto, "Animal cadastrado com sucesso.");
        }
    }
}