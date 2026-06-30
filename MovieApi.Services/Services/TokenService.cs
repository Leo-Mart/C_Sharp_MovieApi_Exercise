using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MovieApi.Contracts.Contracts;
using MovieApi.Core.Models;

namespace MovieApi.Services.Services
{
  public class TokenService(IConfiguration config ) : ITokenService
  {
    private readonly IConfiguration _config = config;
    public string CreateToken(User user)
    {
      var claims = new List<Claim>
      {
          new Claim(ClaimTypes.Email, user.Email),
          new Claim(ClaimTypes.GivenName, user.FirstName),
          new Claim(ClaimTypes.Role, "Admin")
      };

      var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Secret"]!));
      var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

      var token = new JwtSecurityToken(
        issuer: _config["JwtSettings:Issuer"],
        audience: _config["JwtSettings:Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(30),
        signingCredentials: signingCredentials
      );

      return new JwtSecurityTokenHandler().WriteToken(token);
    }
  }
}