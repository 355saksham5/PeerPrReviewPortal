using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using ReviewPortalApi.Models;
using System.Text;
using ReviewPortalApi.Models.Users;

namespace ReviewPortalApi.Utils;

public static class JwtManager
{
    public static string GenerateToken(User user, JwtOption jwtOption)
    {
	    var symmetricKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOption.Secret));
		var tokenHandler = new JwtSecurityTokenHandler();

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.UserRole.ToString())
            ]),

            Expires = DateTime.UtcNow.AddSeconds(jwtOption.ExpiryInSeconds),
            Issuer = jwtOption.Issuer,
            Audience = jwtOption.Audience,
            SigningCredentials = new SigningCredentials(symmetricKey,
                SecurityAlgorithms.HmacSha256Signature)
        };

        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        var token = tokenHandler.WriteToken(securityToken);

        return token;
    }
}