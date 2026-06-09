using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AdocaoAnimais.Application.DTOs.Animal;
using AdocaoAnimais.Domain.Entities;

namespace AdocaoAnimais.Application.Mappings
{
    public class AnimalProfile : Profile
    {
        public AnimalProfile()
        {
            CreateMap<Animal, AnimalDto>()
                .ForMember(dest => dest.Especie, opt => opt.MapFrom(src => src.Especie.ToString()))
                .ForMember(dest => dest.Porte, opt => opt.MapFrom(src => src.Porte.ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.NomeProtetor, opt => opt.MapFrom(src => src.Usuario.Nome))
                .ForMember(dest => dest.TelefoneProtetor, opt => opt.MapFrom(src => src.Usuario.Telefone));

            CreateMap<CriarAnimalDto, Animal>();
            CreateMap<AtualizarAnimalDto, Animal>();
        }
    }
}