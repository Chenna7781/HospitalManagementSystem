using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using HospitalManagementSystem.DTO_s.AppointmentDtos;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _service;

        public AppointmentsController(
            IAppointmentService service)
        {
            _service = service;
        }

        //To create an Appointment
        [HttpPost]
        public async Task<IActionResult> BookAppointment(
            AddAppointmentDto dto)
        {
            await _service.BookAppointmentAsync(dto);

            return StatusCode(
                201,
                "Appointment Booked Successfully.");
        }

        // to cancel an appointmnet
        [HttpPut("cancel/{appointmentId}")]
        public async Task<IActionResult> CancelBooking(
            int appointmentId)
        {
            await _service.CancelBookingAsync(appointmentId);

            return Ok("Appointment Cancelled Successfully.");
        }

        // to fetch appointments data
        [HttpGet]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments =
                await _service.GetAllAppointmentsAsync();

            return Ok(appointments);
        }

        //to fetch appointments of specific doc
        [HttpGet("doctor/{doctorCode}")]
        public async Task<IActionResult> GetAppointmentsSpecificDoc(
            int doctorCode)
        {
            var result =
                await _service
                .GetAppointmentsSpecificDocAsync(doctorCode);

            return Ok(result);
        }

        //conslidated report
        [HttpGet("ConsolidatedView")]
        public async Task<IActionResult> GetConsolidatedView()
        {
            var result =
                await _service.GetConsolidatedViewAsync();

            return Ok(result);
        }

        //doctors more than 2 appointments
        [HttpGet("MoreThan2Appointments")]
        public async Task<IActionResult> GetDocMoreAppointments()
        {
            var result =
                await _service.GetDocMoreAppointmentsAsync();

            return Ok(result);
        }

        //total revenue by specialization
        [HttpGet("totalrevenue")]
        public async Task<IActionResult> GetConsultationRevenue()
        {
            var result =
                await _service.GetConsultationRevenueAsync();

            return Ok(result);
        }

        //upcoming 7 days appointments
        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcomingAppointments()
        {
            var result =
                await _service.GetUpcomingAppointmentsAsync();

            return Ok(result);
        }

        //same day appointments for a doctor
        [HttpGet("duplicates")]
        public async Task<IActionResult> GetSameDoctorSameDayAppointments()
        {
            var result =
                await _service
                .GetSameDoctorSameDayAppointmentsAsync();

            return Ok(result);
        }
    }
}