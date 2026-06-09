using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Adocao;
using AdocaoAnimais.Domain.Enums;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Adocoes.Commands;

public record ResponderAdocaoCommand(Guid AdocaoId, ResponderAdocaoDto Dto, Guid ProtetorId) : IRequest<ApiResponse<AdocaoDto>>;

public class ResponderAdocaoCommandHandler : IRequestHandler<ResponderAdocaoCommand, ApiResponse<AdocaoDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ResponderAdocaoCommandHandler(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ApiResponse<AdocaoDto>> Handle(ResponderAdocaoCommand request, CancellationToken ct)
    {
        var adocao = await _uow.Adocoes.ObterPorIdAsync(request.AdocaoId);
        if (adocao is null)
            return ApiResponse<AdocaoDto>.Falha("Solicitação não encontrada.");

        if (adocao.Animal.UsuarioId != request.ProtetorId)
            return ApiResponse<AdocaoDto>.Falha("Você não tem permissão para responder esta solicitação.");

        if (adocao.Status != StatusAdocao.Pendente)
            return ApiResponse<AdocaoDto>.Falha("Esta solicitação já foi respondida.");

        adocao.Status = request.Dto.Status;
        adocao.MensagemResposta = request.Dto.MensagemResposta;
        adocao.DataResposta = DateTime.UtcNow;
        adocao.AtualizadoEm = DateTime.UtcNow;

        // Atualiza status do animal conforme resposta
        adocao.Animal.Status = request.Dto.Status == StatusAdocao.Aprovada
            ? StatusAnimal.Adotado
            : StatusAnimal.Disponivel;

        await _uow.Adocoes.AtualizarAsync(adocao);
        await _uow.Animais.AtualizarAsync(adocao.Animal);
        await _uow.SalvarAsync();

        return ApiResponse<AdocaoDto>.Ok(_mapper.Map<AdocaoDto>(adocao), "Resposta registrada com sucesso.");
    }
}