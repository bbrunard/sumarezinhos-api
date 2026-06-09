using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdocaoAnimais.Domain.DTOs.Auth;
using AdocaoAnimais.Domain.Entities;

namespace AdocaoAnimais.Domain.Interfaces;

public interface IJwtService
{
    TokenDto GerarToken(Usuario usuario);
}