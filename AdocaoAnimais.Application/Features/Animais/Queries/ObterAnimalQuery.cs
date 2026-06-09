using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Animal;
using AdocaoAnimais.Domain.Interfaces;
 
namespace AdocaoAnimais.Application.Features.Animais.Queries;
 
public record ObterAnimalQuery(Guid Id) : IRequest<ApiResponse<AnimalDto>>;
 
public class ObterAnimalQueryHandler : IRequestHandler<ObterAnimalQuery, ApiResponse<AnimalDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
 
    public ObterAnimalQueryHandler(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }
 
    public async Task<ApiResponse<AnimalDto>> Handle(ObterAnimalQuery request, CancellationToken ct)
    {
        var animal = await _uow.Animais.ObterPorIdAsync(request.Id);
        if (animal is null)
            return ApiResponse<AnimalDto>.Falha("Animal não encontrado.");
 
        return ApiResponse<AnimalDto>.Ok(_mapper.Map<AnimalDto>(animal));
    }
}