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
using AdocaoAnimais.Application.DTOs.Animal;
using AdocaoAnimais.Application.Features.Animais.Commands;
using AdocaoAnimais.Application.Features.Animais.Queries;
using AdocaoAnimais.Domain.Enums;

namespace AdocaoAnimais.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnimaisController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<CriarAnimalDto> _criarValidator;

    public AnimaisController(IMediator mediator, IValidator<CriarAnimalDto> criarValidator)
    {
        _mediator       = mediator;
        _criarValidator = criarValidator;
    }

    private Guid UsuarioLogadoId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")!);

    /// <summary>Lista animais disponíveis com filtros opcionais.</summary>
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] EspecieAnimal? especie,
        [FromQuery] PorteAnimal? porte,
        [FromQuery] string? sexo,
        [FromQuery] bool apenasDisponiveis = true)
    {
        var resultado = await _mediator.Send(
            new ListarAnimaisQuery(especie, porte, sexo, apenasDisponiveis));
        return Ok(resultado);
    }

    /// <summary>Obtém os detalhes de um animal pelo ID.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var resultado = await _mediator.Send(new ObterAnimalQuery(id));
        return resultado.Sucesso ? Ok(resultado) : NotFound(resultado);
    }

    /// <summary>Lista os animais cadastrados pelo usuário autenticado.</summary>
    [HttpGet("meus")]
    [Authorize]
    public async Task<IActionResult> MeusAnimais()
    {
        var resultado = await _mediator.Send(new ListarAnimaisDoUsuarioQuery(UsuarioLogadoId));
        return Ok(resultado);
    }

    /// <summary>Cadastra um novo animal para adoção.</summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Criar([FromBody] CriarAnimalDto dto)
    {
        var validation = await _criarValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(ApiResponse<object>.Falha("Dados inválidos.",
                validation.Errors.Select(e => e.ErrorMessage)));

        var resultado = await _mediator.Send(new CriarAnimalCommand(dto, UsuarioLogadoId));
        return resultado.Sucesso ? CreatedAtAction(nameof(ObterPorId),
            new { id = resultado.Dados!.Id }, resultado) : BadRequest(resultado);
    }

    /// <summary>Atualiza um animal existente (somente o dono).</summary>
    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarAnimalDto dto)
    {
        var resultado = await _mediator.Send(new AtualizarAnimalCommand(id, dto, UsuarioLogadoId));
        return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
    }

    /// <summary>Remove um animal (somente o dono).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Remover(Guid id)
    {
        var resultado = await _mediator.Send(new RemoverAnimalCommand(id, UsuarioLogadoId));
        return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
    }
}