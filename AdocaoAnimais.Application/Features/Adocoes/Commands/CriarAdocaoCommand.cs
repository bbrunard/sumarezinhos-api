using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using AdocaoAnimais.Application.Common;
using AdocaoAnimais.Application.DTOs.Adocao;
using AdocaoAnimais.Domain.Entities;
using AdocaoAnimais.Domain.Enums;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Application.Features.Adocoes.Commands;

public record CriarAdocaoCommand(CriarAdocaoDto Dto, Guid AdotanteId) : IRequest<ApiResponse<AdocaoDto>>;

public class CriarAdocaoCommandHandler : IRequestHandler<CriarAdocaoCommand, ApiResponse<AdocaoDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CriarAdocaoCommandHandler(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ApiResponse<AdocaoDto>> Handle(CriarAdocaoCommand request, CancellationToken ct)
    {
        var animal = await _uow.Animais.ObterPorIdAsync(request.Dto.AnimalId);
        if (animal is null)
            return ApiResponse<AdocaoDto>.Falha("Animal não encontrado.");

        if (animal.Status != StatusAnimal.Disponivel)
            return ApiResponse<AdocaoDto>.Falha("Este animal não está disponível para adoção.");

        if (animal.UsuarioId == request.AdotanteId)
            return ApiResponse<AdocaoDto>.Falha("Você não pode solicitar a adoção do próprio animal.");

        var adocao = new Adocao
        {
            AnimalId = request.Dto.AnimalId,
            AdotanteId = request.AdotanteId,
            Motivacao = request.Dto.Motivacao,
            Status = StatusAdocao.Pendente
        };

        animal.Status = StatusAnimal.Reservado;
        await _uow.Animais.AtualizarAsync(animal);
        await _uow.Adocoes.AdicionarAsync(adocao);
        await _uow.SalvarAsync();

        var salva = await _uow.Adocoes.ObterPorIdAsync(adocao.Id);
        return ApiResponse<AdocaoDto>.Ok(_mapper.Map<AdocaoDto>(salva), "Solicitação enviada com sucesso.");
    }
}