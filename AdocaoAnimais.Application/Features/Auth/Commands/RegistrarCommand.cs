using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Auth;
using AdocaoAnimais.Domain.Entities;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Auth.Commands;

public record RegistrarCommand(RegistrarDto Dto) : IRequest<ApiResponse<UsuarioRegistradoDto>>;

public class UsuarioRegistradoDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
}

public class RegistrarCommandHandler : IRequestHandler<RegistrarCommand, ApiResponse<UsuarioRegistradoDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public RegistrarCommandHandler(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ApiResponse<UsuarioRegistradoDto>> Handle(RegistrarCommand request, CancellationToken ct)
    {
        var existe = await _uow.Usuarios.ObterPorEmailAsync(request.Dto.Email);
        if (existe is not null)
            return ApiResponse<UsuarioRegistradoDto>.Falha("E-mail já cadastrado.");

        var usuario = _mapper.Map<Usuario>(request.Dto);
        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(request.Dto.Senha);

        await _uow.Usuarios.AdicionarAsync(usuario);
        await _uow.SalvarAsync();

        return ApiResponse<UsuarioRegistradoDto>.Ok(new UsuarioRegistradoDto
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Tipo = usuario.Tipo.ToString()
        }, "Usuário registrado com sucesso.");
    }
}