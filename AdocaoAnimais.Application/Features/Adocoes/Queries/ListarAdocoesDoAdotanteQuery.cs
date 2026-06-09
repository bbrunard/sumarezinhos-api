using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Adocao;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Adocoes.Queries;

public record ListarAdocoesDoAdotanteQuery(Guid AdotanteId) : IRequest<ApiResponse<IEnumerable<AdocaoDto>>>;

public class ListarAdocoesDoAdotanteQueryHandler : IRequestHandler<ListarAdocoesDoAdotanteQuery, ApiResponse<IEnumerable<AdocaoDto>>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ListarAdocoesDoAdotanteQueryHandler(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ApiResponse<IEnumerable<AdocaoDto>>> Handle(ListarAdocoesDoAdotanteQuery request, CancellationToken ct)
    {
        var adocoes = await _uow.Adocoes.ListarPorAdotanteAsync(request.AdotanteId);
        return ApiResponse<IEnumerable<AdocaoDto>>.Ok(_mapper.Map<IEnumerable<AdocaoDto>>(adocoes));
    }
}