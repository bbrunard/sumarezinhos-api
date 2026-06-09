using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Animal;
using AdocaoAnimais.Domain.Enums;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Animais.Queries;
 
public record ListarAnimaisQuery(EspecieAnimal? Especie, PorteAnimal? Porte, string? Sexo, bool ApenasDisponiveis)
    : IRequest<ApiResponse<IEnumerable<AnimalDto>>>;
 
public class ListarAnimaisQueryHandler : IRequestHandler<ListarAnimaisQuery, ApiResponse<IEnumerable<AnimalDto>>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
 
    public ListarAnimaisQueryHandler(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }
 
    public async Task<ApiResponse<IEnumerable<AnimalDto>>> Handle(ListarAnimaisQuery request, CancellationToken ct)
    {
        var animais = request.Especie.HasValue || request.Porte.HasValue || request.Sexo is not null
            ? await _uow.Animais.FiltrarAsync(request.Especie, request.Porte, request.Sexo)
            : request.ApenasDisponiveis
                ? await _uow.Animais.ListarDisponiveisAsync()
                : await _uow.Animais.ListarTodosAsync();
 
        return ApiResponse<IEnumerable<AnimalDto>>.Ok(_mapper.Map<IEnumerable<AnimalDto>>(animais));
    }
}