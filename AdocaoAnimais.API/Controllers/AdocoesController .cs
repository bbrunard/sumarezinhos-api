using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Adocao;
using AdocaoAnimais.Application.Features.Adocoes.Commands;
using AdocaoAnimais.Application.Features.Adocoes.Queries;

namespace AdocaoAnimais.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AdocoesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<CriarAdocaoDto> _criarValidator;

    public AdocoesController(IMediator mediator, IValidator<CriarAdocaoDto> criarValidator)
    {
        _mediator       = mediator;
        _criarValidator = criarValidator;
    }

    private Guid UsuarioLogadoId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")!);

    /// <summary>Envia uma solicitação de adoção para um animal.</summary>
    [HttpPost]
    public async Task<IActionResult> Solicitar([FromBody] CriarAdocaoDto dto)
    {
        var validation = await _criarValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<object>.Falha("Dados inválidos.",
                validation.Errors.Select(e => e.ErrorMessage)));

        var resultado = await _mediator.Send(new CriarAdocaoCommand(dto, UsuarioLogadoId));
        return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
    }

    /// <summary>Lista as solicitações feitas pelo usuário autenticado (adotante).</summary>
    [HttpGet("minhas")]
    public async Task<IActionResult> MinhasSolicitacoes()
    {
        var resultado = await _mediator.Send(new ListarAdocoesDoAdotanteQuery(UsuarioLogadoId));
        return Ok(resultado);
    }

    /// <summary>Lista as solicitações recebidas nos animais do protetor autenticado.</summary>
    [HttpGet("recebidas")]
    public async Task<IActionResult> Recebidas()
    {
        var resultado = await _mediator.Send(new ListarAdocoesDoProtetorQuery(UsuarioLogadoId));
        return Ok(resultado);
    }

    /// <summary>Aprova ou recusa uma solicitação de adoção (somente o protetor do animal).</summary>
    [HttpPut("{id:guid}/responder")]
    public async Task<IActionResult> Responder(Guid id, [FromBody] ResponderAdocaoDto dto)
    {
        var resultado = await _mediator.Send(new ResponderAdocaoCommand(id, dto, UsuarioLogadoId));
        return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
    }
}