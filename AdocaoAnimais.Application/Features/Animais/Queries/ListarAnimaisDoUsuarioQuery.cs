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
 
public record ListarAnimaisDoUsuarioQuery(Guid UsuarioId) : IRequest<ApiResponse<IEnumerable<AnimalDto>>>;
 
public class ListarAnimaisDoUsuarioQueryHandler : IRequestHandler<ListarAnimaisDoUsuarioQuery, ApiResponse<IEnumerable<AnimalDto>>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
 
    public ListarAnimaisDoUsuarioQueryHandler(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }
 
    public async Task<ApiResponse<IEnumerable<AnimalDto>>> Handle(ListarAnimaisDoUsuarioQuery request, CancellationToken ct)
    {
        var animais = await _uow.Animais.ListarPorUsuarioAsync(request.UsuarioId);
        return ApiResponse<IEnumerable<AnimalDto>>.Ok(_mapper.Map<IEnumerable<AnimalDto>>(animais));
    }
}