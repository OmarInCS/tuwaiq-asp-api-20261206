using System;
using ClinicApp.DTOs;
using ClinicApp.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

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

        return new AccountTokenDto();
    }
}
