using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        // GET : BaseUrl/api/Clinics
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await _clinicService.GetAllAsync(ct));
        }


        // GET : BaseUrl/api/Clinics/{id}
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
        {
            var clinic = await _clinicService.GetByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }


        // POST : BaseUrl/api/Clinics
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct)
        {
            var clinic = await _clinicService.CreateAsync(dto, ct);
            //201 created
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
            /*
            ActionName --> action that can retrieve the created resource
            RouteValues --> values required to execute the action
            Value --> the created resource return in the response body
            Status code --> 201 created
            */
        }


        // PUT : BaseUrl/api/Clinics/{id}
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct)
        {
            return await _clinicService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        }


        // PATCH : BaseUrl/api/Clinics/{id}/status
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct)
        {
            return await _clinicService.ChangeStatusAsync(id, dto, ct) ? NoContent() : NotFound();
        }



        // DELETE : BaseUrl/api/Clinics/{id}/status
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            return await _clinicService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }
    }
}
