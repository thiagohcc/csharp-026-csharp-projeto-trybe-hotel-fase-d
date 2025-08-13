using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TrybeHotel.Models;
using TrybeHotel.Dto;

namespace TrybeHotel.Services
{
    public class TokenGenerator
    {
        private readonly TokenOptions _tokenOptions;
        public TokenGenerator()
        {
           _tokenOptions = new TokenOptions {
                Secret = "4d82a63bbdc67c1e4784ed6587f3730c",
                ExpiresDay = 1
           };

        }
        public string Generate(UserDto user)
        {
            // Usa o JwtSecurityTokenhandler para lidar com o token (lib jwt)
            var tokenHandler = new JwtSecurityTokenHandler();
            // Descreve informações sobre o token (lib tokens)
            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                // Recebe as claims
                Subject = AddClaims(user),
                // Credenciais de assinatura do token
                SigningCredentials = new SigningCredentials(
                    // Codifica de string para bites a chave secreta e transforma em uma chame simétrica
                    new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_tokenOptions.Secret)),
                    // Seleciona o tipo de criptografia que vai usar para criptografar os bites
                    SecurityAlgorithms.HmacSha256Signature
                ),
                // Adiciona o tempo de duração do token
                Expires = DateTime.Now.AddDays(_tokenOptions.ExpiresDay)
            };
            // Cria o token
            var token = tokenHandler.CreateToken(tokenDescriptor);
            // Transforma o token em string
            var stringToken = tokenHandler.WriteToken(token);
            return stringToken;
        }

        private ClaimsIdentity AddClaims(UserDto user)
        {
            // Cria as Claims
            var claims = new ClaimsIdentity();
            claims.AddClaim(new Claim(ClaimTypes.Email, user.Email!));
            claims.AddClaim(new Claim(ClaimTypes.Role, user.UserType!));
            return claims;
        }
    }
}