using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdocaoAnimais.Application.DTOs.Usuario;
using AdocaoAnimais.Application.Features.Usuarios.Commands;
using AdocaoAnimais.Application.Features.Usuarios.Queries;

namespace AdocaoAnimais.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsuariosController(IMediator mediator) => _mediator = mediator;

    private Guid UsuarioLogadoId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")!);

    /// <summary>Retorna os dados do perfil do usuário autenticado.</summary>
    [HttpGet("perfil")]
    public async Task<IActionResult> Perfil()
    {
        var resultado = await _mediator.Send(new ObterPerfilQuery(UsuarioLogadoId));
        return resultado.Sucesso ? Ok(resultado) : NotFound(resultado);
    }

    /// <summary>Atualiza os dados do perfil do usuário autenticado.</summary>
    [HttpPut("perfil")]
    public async Task<IActionResult> AtualizarPerfil([FromBody] AtualizarUsuarioDto dto)
    {
        var resultado = await _mediator.Send(new AtualizarUsuarioCommand(UsuarioLogadoId, dto));
        return resultado.Sucesso ? Ok(resultado) : BadRequest(resultado);
    }
}