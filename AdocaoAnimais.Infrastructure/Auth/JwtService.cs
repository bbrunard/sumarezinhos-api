using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using AdocaoAnimais.Domain.DTOs.Auth;
using AdocaoAnimais.Domain.Entities;
using AdocaoAnimais.Domain.Interfaces;

namespace AdocaoAnimais.Infrastructure.Auth
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;
    
        public JwtService(IConfiguration config) => _config = config;
    
        public TokenDto GerarToken(Usuario usuario)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
    
            var credenciais = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    
            var expiracao = DateTime.UtcNow.AddHours(
                int.Parse(_config["Jwt:ExpiresInHours"] ?? "24"));
    
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Role, usuario.Tipo.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
    
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expiracao,
                signingCredentials: credenciais);
    
            return new TokenDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                NomeUsuario = usuario.Nome,
                Email = usuario.Email,
                Tipo = usuario.Tipo.ToString(),
                Expiracao = expiracao
            };
        }
    }
}