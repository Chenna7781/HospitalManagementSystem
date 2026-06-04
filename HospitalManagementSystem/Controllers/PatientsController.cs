using HospitalManagementSystem.DTO_s.PatientDtos;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace HospitalManagementSystem.Controllers
{ 

    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _service;

        public PatientController(
            IPatientService service)
        {
            _service = service;
        }

        // GET : api/patient

        [HttpGet]
        public async Task<IActionResult>
            GetAllPatients()
        {
            var patients =
                await _service
                    .GetAllPatientsAsync();

            return Ok(patients);
        }

        // POST : api/patient

        [HttpPost]
        public async Task<IActionResult>AddPatient( CreatePatientDto dto)
        {
            await _service.AddPatientAsync(dto);

            return Ok(new
            {
                Message = "Patient Added Successfully"
            });
        }

        // PUT : api/patient

        [HttpPut]
        public async Task<IActionResult> UpdatePatient(UpdatePatientDto dto)
        {
            await _service.UpdatePatientAsync(dto);

            return Ok(new
            {
                Message =
                    "Patient Updated Successfully"
            });
        }


        // DELETE : api/patient/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeactivatePatient(
            int id)
        {
            await _service.DeletePatientAsync(id);

            return Ok(new
            {
                Message = "Patient Deactivated Successfully"
            });
        }
    }

}

