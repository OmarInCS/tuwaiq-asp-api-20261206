using ClinicApp.DTOs;
using ClinicApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly AccountService service;

        public AccountsController(AccountService service)
        {
            this.service = service;
        }


        [HttpPost("Login")]
        [ProducesResponseType<AccountTokenDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Login(AccountLoginDto fromReq)
        {
            try {
                var dto = await service.LoginAsync(fromReq);
            } catch(Exception ex)
            {
                return NotFound(ex.Message);
            }
            return Ok();
        }
    }
}
