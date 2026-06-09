using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Auth;
using TokenDto = AdocaoAnimais.Domain.DTOs.Auth.TokenDto;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Auth.Commands;

public record LoginCommand(LoginDto Dto) : IRequest<ApiResponse<TokenDto>>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<TokenDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(IUnitOfWork uow, IJwtService jwtService) { _uow = uow; _jwtService = jwtService; }

    public async Task<ApiResponse<TokenDto>> Handle(LoginCommand request, CancellationToken ct)
    {
        var usuario = await _uow.Usuarios.ObterPorEmailAsync(request.Dto.Email);
        if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Dto.Senha, usuario.SenhaHash))
            return ApiResponse<TokenDto>.Falha("E-mail ou senha inválidos.");

        if (!usuario.Ativo)
            return ApiResponse<TokenDto>.Falha("Usuário inativo.");

        var token = _jwtService.GerarToken(usuario);
        return ApiResponse<TokenDto>.Ok(token);
    }
}