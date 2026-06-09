using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AdocaoAnimais.Domain.Entities;
using AdocaoAnimais.Application.DTOs.Usuario;
using AdocaoAnimais.Application.DTOs.Auth;

namespace AdocaoAnimais.Application.Mappings
{
    public class UsuarioProfile : Profile
    {
        public UsuarioProfile()
        {
            CreateMap<Usuario, UsuarioDto>()
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo.ToString()));

            CreateMap<RegistrarDto, Usuario>()
                .ForMember(dest => dest.SenhaHash, opt => opt.Ignore());
        }   
    }
}