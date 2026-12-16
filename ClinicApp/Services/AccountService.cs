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

public class AccountService
{
    private readonly JwtOptions options;
    private readonly UserManager<IdentityUser> userManager;
    private readonly SignInManager<IdentityUser> signInManager;

    public AccountService(
        IOptions<JwtOptions> options,
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager
    )
    {
        this.options = options.Value;
        this.userManager = userManager;
        this.signInManager = signInManager;
    }


    public async Task<AccountTokenDto> LoginAsync(AccountLoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);

        if (user is null)
        {
            throw new Exception("Invalid email or password!!");
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            throw new Exception("Invalid email or password!!");
        }

        return await GenerateTokenAsync(user);
    }


    public async Task<AccountReadDto> CreateAsync(AccountCreateDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);

        if (user is not null)
        {
            throw new Exception("User already exists!!");
        }

        user = new IdentityUser
        {
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            UserName = dto.Email,
        };

        var result = await userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            throw new Exception("User creation failed!!");
        }

        return new AccountReadDto
        {
            Id = user.Id,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber
        };
    }


    public async Task<AccountReadDto> DeleteAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);

        if (user is null)
        {
            throw new Exception("User not found!!");
        }

        var result = await userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            throw new Exception("User deletion failed!!");
        }

        return new AccountReadDto
        {
            Id = user.Id,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber!
        };
    }


    private async Task<AccountTokenDto> GenerateTokenAsync(IdentityUser user)
    {
        var roles = await userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Role, roles.FirstOrDefault() ?? "")
        };

        var expiresAt = DateTime.Now.AddMinutes(options.AccessTokenMinutes);
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey));

        var token = new JwtSecurityToken(
            claims: claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256
            )
        );

        return new AccountTokenDto
        {
            ExpiresAt = expiresAt,
            Token = new JwtSecurityTokenHandler().WriteToken(token)
        };
    }
}
