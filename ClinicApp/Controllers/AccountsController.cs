using ClinicApp.DTOs;
using ClinicApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly TokenService tokenService;
        private readonly UserManager<IdentityUser> userManager;
        private readonly SignInManager<IdentityUser> signInManager;

        public AccountsController(TokenService tokenService, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            this.tokenService = tokenService;
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        [HttpPost("Login")]
        public async Task<ActionResult> Login(AccountLoginDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email.Trim());

            if (user == null)
            {
                return Unauthorized("Invalid emnail or password!!");
            }

            var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return Unauthorized("Invalid emnail or password!!");
            }

            var account = new AccountReadDto
            {
                Id = user.Id,
                Email = user.Email!,
                Username = user.UserName!,
                AccessToken = tokenService.CreateAccessToken(user),
            };

            return Ok(account);
        }
    }
}
