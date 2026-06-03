using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Estacionamento.Services;

public class TokenService{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config){
        _config = config;
    }

    public string GenerateToken(string username){
        var jwtKey = _config["Jwt:key"] ?? throw new InvalidOperationException("JWT key não configurada");
        var key = Encoding.UTF8.GetBytes(jwtKey);

        var claims = new[]{
            new Claim(ClaimTypes.Name, username)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);    
    }
}