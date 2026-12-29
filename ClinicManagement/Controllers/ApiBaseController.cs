using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class ApiBaseController : ControllerBase
    {
        /*
        {
            "title": "One or more validation errors occured",
            "status": 400,
            "errors": {
                "PatientId": ["Patient is required"],
                "StartTime": [
                    "Start time must be in the future",
                    "Doctor is already booked at this time"
                ]
            }
        }
        */


        [NonAction]
        public ModelStateDictionary ToModelState(ValidationResult result)
        {
            var modelStateDictionary = new ModelStateDictionary();
            foreach (var error in result.Errors)
            {
                modelStateDictionary.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return modelStateDictionary;
        }
    }
}
