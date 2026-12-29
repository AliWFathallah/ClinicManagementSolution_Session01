using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class PatientsController : ApiBaseController
    {
        private readonly IPatientService _patientService;
        private readonly IValidator<CreatePatientDto> _createValidator;
        private readonly IValidator<UpdatePatientDto> _updateValidator;

        public PatientsController(IPatientService patientService, IValidator<CreatePatientDto> createValidator, IValidator<UpdatePatientDto> updateValidator)
        {
            _patientService = patientService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await _patientService.GetAllAsync(ct));
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken ct)
        {
            var patient = await _patientService.GetByIdAsync(id, ct);
            return patient is null ? NotFound() : Ok(patient);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct)
        {
            /*
                 ValidationResult object
                 -- 2 props:

                 1] IsValid
                 --> true: all validation rules pass
                 --> false: at least one validation rule failed

                 2] Errors
                 --> List<ValidationFailure>
                 --> Contains the details about every validation rule that failed
                 --> each ValidationFailure object provides info:
                 -- PropertyName: the name of the prop that failed validation
                 -- ErrorMessage: the validation error message
                 -- AttemptedValue: the value that the user provided
            */

            /*
                PropertyName: FullName
                ErrorMessage: The length of Full Name must be between 3 and 100 characters
                AttemptedValue: Al
            */

            var result = await _createValidator.ValidateAsync(dto, ct);
            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            var patient = await _patientService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }


        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int id, UpdatePatientDto dto, CancellationToken ct)
        {
            var result = await _updateValidator.ValidateAsync(dto, ct);
            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            return await _patientService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        }



        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return await _patientService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }



        [HttpGet("{id:int}/appointments")]
        [ProducesResponseType(typeof(IEnumerable<AppointmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetPatientHistory(int id, CancellationToken ct)
        {
            var appointments = await _patientService.GetPatientAppointments(id, ct);
            return Ok(appointments);
        }
    }
}
