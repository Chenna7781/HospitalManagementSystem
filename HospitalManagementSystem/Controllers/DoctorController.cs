using Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using HospitalManagementSystem.DTO_s.DoctorDtos;

namespace HospitalManagementSystem.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _service;

        public DoctorsController(
            IDoctorService service)
        {
            _service = service;
        }

        // add a doctor
        [HttpPost]
        public async Task<IActionResult>
            AddDoctor(AddDoctorDto dto)
        {
            await _service.AddDoctorAsync(dto);

            return StatusCode(
                201,
                "Doctor Added Successfully.");
        }

        //update availablity of doctor
        [HttpPut("{doctorCode}")]
        public async Task<IActionResult>
            UpdateAvailability(
                int doctorCode,
                UpdateDoctorDto dto)
        {
            await _service
                .UpdateAvailabilityAsync(
                    doctorCode,
                    dto);

            return Ok(
                "Availability Updated Successfully.");
        }

        // to fetch all doctor
        [HttpGet]
        public async Task<IActionResult>
            GetAllDoctors()
        {
            var doctors =
                await _service.GetAllDoctorsAsync();

            return Ok(doctors);
        }

        //fetch doctor by specialization
        [HttpGet("specialization/{specialization}")]
        public async Task<IActionResult>
            GetDoctorsBySpecialization(
                string specialization)
        {
            var doctors =
                await _service
                .GetDoctorsBySpecializationAsync(
                    specialization);

            return Ok(doctors);
        }
    }
}
