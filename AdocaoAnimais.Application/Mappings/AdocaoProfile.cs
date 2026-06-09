using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AdocaoAnimais.Domain.Entities;
using AdocaoAnimais.Application.DTOs.Adocao;

namespace AdocaoAnimais.Application.Mappings
{
    public class AdocaoProfile : Profile
    {
        public AdocaoProfile()
        {
            CreateMap<Adocao, AdocaoDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.NomeAnimal, opt => opt.MapFrom(src => src.Animal.Nome))
                .ForMember(dest => dest.FotoAnimal, opt => opt.MapFrom(src => src.Animal.FotoUrl))
                .ForMember(dest => dest.NomeAdotante, opt => opt.MapFrom(src => src.Adotante.Nome))
                .ForMember(dest => dest.TelefoneAdotante, opt => opt.MapFrom(src => src.Adotante.Telefone));

            CreateMap<CriarAdocaoDto, Adocao>();
        }
    }
}