using ClinicApp.DTOs;
using ClinicApp.Helpers;
using ClinicApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ClinicApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService service;
        private readonly AppointmentRulesOptions rules;

        public AppointmentsController(
            AppointmentService service, 
            IOptionsMonitor<AppointmentRulesOptions> options
        )
        {
            this.service = service;
            this.rules = options.CurrentValue;
        }
        

        [HttpGet]
        [ProducesResponseType<List<AppointmentReadDto>>(StatusCodes.Status200OK)]
        public ActionResult GetMany()
        {
            return Ok(service.GetMany());
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType<AppointmentReadDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public ActionResult GetOne(int id)
        {
            var dto = service.GetOne(id);

            if (dto == null)
            {
                return NotFound();
            }

            return Ok(dto);
        }


        [HttpPost]
        [ProducesResponseType<AppointmentReadDto>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public ActionResult Create([FromBody] AppointmentCreateDto fromReq)
        {
            if (fromReq.ScheduledAt < DateTime.Now)
            {
                ModelState.AddModelError(nameof(fromReq.ScheduledAt), "Schedule date can't be a past date");
                return ValidationProblem(ModelState);
            }

            if (fromReq.ScheduledAt > rules.MaxAdvanceDate)
            {
                ModelState.AddModelError(nameof(fromReq.ScheduledAt), $"Schedule date can't be after date {rules.MaxAdvanceDate}");
                return ValidationProblem(ModelState);
            }


            var dto = service.Create(fromReq);
            return Created($"/appointments/{dto.Id}", dto);
        }


        [HttpPatch("{id:int}")]
        [ProducesResponseType<AppointmentReadDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public ActionResult Update(int id, AppointmentUpdateDto fromReq)
        {
            if (fromReq.ScheduledAt < DateTime.Now)
            {
                ModelState.AddModelError(nameof(fromReq.ScheduledAt), "Schedule date can't be a past date");
                return ValidationProblem(ModelState);
            }

            if (fromReq.ScheduledAt > rules.MaxAdvanceDate)
            {
                ModelState.AddModelError(nameof(fromReq.ScheduledAt), $"Schedule date can't be after date {rules.MaxAdvanceDate}");
                return ValidationProblem(ModelState);
            }

            var dto = service.Update(id, fromReq);

            if (dto == null)
            {
                return NotFound();
            }

            return Ok(dto);
        }


    }
}
