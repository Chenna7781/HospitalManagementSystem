using AutoMapper;
using HospitalManagementSystem.DTO_s.AppointmentDtos;
using HospitalManagementSystem.Helpers;
using Validations;
using Repositories.Interfaces;
using Models;
using Services.Interfaces;

namespace Services.Implementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentsRepo _repository;
        private readonly IMapper _mapper;

        public AppointmentService(
            IAppointmentsRepo repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task BookAppointmentAsync(
            AddAppointmentDto dto)
        {
            AppointmentValidation.Validate(dto);

            Appointments appointment =
                _mapper.Map<Appointments>(dto);

            await _repository
                .BookAppointmentAsync(appointment);
        }

        public async Task CancelBookingAsync(
            int appointmentId)
        {
            await _repository
                .CancelBookingAsync(appointmentId);
        }

        public async Task<IEnumerable<AppointmentResponseDto>>
            GetAllAppointmentsAsync()
        {
            var appointments =
                await _repository
                .GetAllAppointmentsAsync();

            return appointments.Select(a =>
                new AppointmentResponseDto
                {
                    AppointmentId = a.AppointmentId,
                    AppointmentDate = a.AppointmentDate,
                    Status = a.Status
                });
        }

        // ── All methods below: DataTable is converted via .ToJsonList() ──────

        public async Task<List<Dictionary<string, object?>>>
            GetAppointmentsSpecificDocAsync(
                int doctorCode)
        {
            var dt = await _repository
                .GetAppointmentsSpecificDocAsync(doctorCode);

            return dt.ToJsonList();
        }

        public async Task<List<Dictionary<string, object?>>>
            GetConsolidatedViewAsync()
        {
            var dt = await _repository
                .GetConsolidatedViewAsync();

            return dt.ToJsonList();
        }

        public async Task<List<Dictionary<string, object?>>>
            GetDocMoreAppointmentsAsync()
        {
            var dt = await _repository
                .GetDocMoreAppointmentsAsync();

            return dt.ToJsonList();
        }

        public async Task<List<Dictionary<string, object?>>>
            GetConsultationRevenueAsync()
        {
            var dt = await _repository
                .GetConsultationRevenueAsync();

            return dt.ToJsonList();
        }

        public async Task<List<Dictionary<string, object?>>>
            GetUpcomingAppointmentsAsync()
        {
            var dt = await _repository
                .GetUpcomingAppointmentsAsync();

            return dt.ToJsonList();
        }

        public async Task<List<Dictionary<string, object?>>>
            GetSameDoctorSameDayAppointmentsAsync()
        {
            var dt = await _repository
                .GetSameDoctorSameDayAppointmentsAsync();

            return dt.ToJsonList();
        }
    }
}