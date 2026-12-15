using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClinicApp.DTOs;
using ClinicApp.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ClinicApp.Services;

public class TokenService
{
    private readonly JwtOptions options;
    private readonly UserManager<IdentityUser> userManager;

    public TokenService(IOptions<JwtOptions> options, UserManager<IdentityUser> userManager)
    {
        this.options = options.Value;
        this.userManager = userManager;
    }


    public AccountTokenDto CreateAccessToken(IdentityUser user)
    {
        var claims = new List<Claim>
        {
            new (JwtRegisteredClaimNames.Sub, user.Id),
            new (JwtRegisteredClaimNames.Email, user.Email!),
        };

        var expiresAt = DateTime.Now.AddMinutes(options.AccessTokenMinutes);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new AccountTokenDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
        };
    }
}
