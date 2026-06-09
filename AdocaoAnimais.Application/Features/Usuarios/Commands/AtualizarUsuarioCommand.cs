using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Usuario;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Usuarios.Commands;

public record AtualizarUsuarioCommand(Guid UsuarioId, AtualizarUsuarioDto Dto) : IRequest<ApiResponse<UsuarioDto>>;

public class AtualizarUsuarioCommandHandler : IRequestHandler<AtualizarUsuarioCommand, ApiResponse<UsuarioDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public AtualizarUsuarioCommandHandler(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ApiResponse<UsuarioDto>> Handle(AtualizarUsuarioCommand request, CancellationToken ct)
    {
        var usuario = await _uow.Usuarios.ObterPorIdAsync(request.UsuarioId);
        if (usuario is null)
            return ApiResponse<UsuarioDto>.Falha("Usuário não encontrado.");

        usuario.Nome = request.Dto.Nome;
        usuario.Telefone = request.Dto.Telefone;
        usuario.Cidade = request.Dto.Cidade;
        usuario.AtualizadoEm = DateTime.UtcNow;

        await _uow.Usuarios.AtualizarAsync(usuario);
        await _uow.SalvarAsync();

        return ApiResponse<UsuarioDto>.Ok(_mapper.Map<UsuarioDto>(usuario), "Perfil atualizado com sucesso.");
    }
}