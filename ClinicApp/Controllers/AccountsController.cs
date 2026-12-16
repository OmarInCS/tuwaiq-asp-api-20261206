using ClinicApp.DTOs;
using ClinicApp.Services;
using Microsoft.AspNetCore.Authorization;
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
            AccountTokenDto dto;
            try {
                dto = await service.LoginAsync(fromReq);
            } catch(Exception ex)
            {
                return NotFound(ex.Message);
            }

            return Ok(dto);
        }


        [HttpPost("Create")]
        [ProducesResponseType<AccountReadDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "APP_ADMIN")]
        public async Task<ActionResult> Create(AccountCreateDto fromReq)
        {
            AccountReadDto dto;
            try {
                dto = await service.CreateAsync(fromReq);
            } catch(Exception ex)
            {
                ModelState.AddModelError(nameof(dto.Email), ex.Message);
                return ValidationProblem(ModelState);
            }
            
            return Created($"/accounts/{dto.Id}", dto);
        }


        [HttpDelete("{id:guid}")]
        [ProducesResponseType<AccountReadDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "APP_ADMIN")]
        public async Task<ActionResult> Delete(string id)
        {
            AccountReadDto dto;
            try {
                dto = await service.DeleteAsync(id);
            } catch(Exception ex)
            {
                return NotFound(ex.Message);
            }
            
            return Ok(dto);
        }
    }
}
