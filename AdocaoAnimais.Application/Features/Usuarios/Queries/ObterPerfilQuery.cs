using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Usuario;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Usuarios.Queries;

public record ObterPerfilQuery(Guid UsuarioId) : IRequest<ApiResponse<UsuarioDto>>;

public class ObterPerfilQueryHandler : IRequestHandler<ObterPerfilQuery, ApiResponse<UsuarioDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ObterPerfilQueryHandler(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ApiResponse<UsuarioDto>> Handle(ObterPerfilQuery request, CancellationToken ct)
    {
        var usuario = await _uow.Usuarios.ObterPorIdAsync(request.UsuarioId);
        if (usuario is null)
            return ApiResponse<UsuarioDto>.Falha("Usuário não encontrado.");

        return ApiResponse<UsuarioDto>.Ok(_mapper.Map<UsuarioDto>(usuario));
    }
}