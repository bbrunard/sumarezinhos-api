using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Auth;
using AdocaoAnimais.Application.Features.Auth.Commands;

namespace AdocaoAnimais.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<RegistrarDto> _registrarValidator;
    private readonly IValidator<LoginDto> _loginValidator;

    public AuthController(
        IMediator mediator,
        IValidator<RegistrarDto> registrarValidator,
        IValidator<LoginDto> loginValidator)
    {
        _mediator           = mediator;
        _registrarValidator = registrarValidator;
        _loginValidator     = loginValidator;
    }

    /// <summary>Registra um novo usuário (protetor ou adotante).</summary>
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] RegistrarDto dto)
    {
        var validation = await _registrarValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<object>.Falha("Dados inválidos.",
                validation.Errors.Select(e => e.ErrorMessage)));

        var resultado = await _mediator.Send(new RegistrarCommand(dto));
        return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
    }

    /// <summary>Realiza login e retorna o token JWT.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var resultado = await _mediator.Send(new LoginCommand(dto));
        return resultado.Sucesso ? Ok(resultado) : Unauthorized(resultado);
    }
}