using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class AppointmentsController : ApiBaseController
    {
        private readonly IAppointemntService _appointemntService;
        private readonly IValidator<CreateAppointmentDto> _createValidator;

        public AppointmentsController(IAppointemntService appointemntService, IValidator<CreateAppointmentDto> createValidator)
        {
            _appointemntService = appointemntService;
            _createValidator = createValidator;
        }


        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AppointmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll([FromQuery] AppointmentQueryParameters query, CancellationToken ct)
        {
            var appointments = await _appointemntService.SearchAsync(query, ct);
            return Ok(appointments);
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AppointmentDto>> GetById(int id, CancellationToken ct)
        {
            var appointment = await _appointemntService.GetByIdAsync(id, ct);
            return appointment is null ? NotFound() : Ok(appointment);
        }


        [HttpPost]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentDto dto, CancellationToken ct)
        {
            var result = await _createValidator.ValidateAsync(dto, ct);
            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            var appointment = await _appointemntService.CreateAsync(dto, ct);

            return CreatedAtAction(nameof(Create), new {id = appointment.Id}, appointment);

        }


        [HttpPost("{id:int}/cancel")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult> Cancel(int id, CancellationToken ct)
        {
            return await _appointemntService.CancelAsync(id, ct) ? NoContent() : NotFound();
        }

    }
}
