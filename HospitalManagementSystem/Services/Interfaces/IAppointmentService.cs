using HospitalManagementSystem.DTO_s.AppointmentDtos;

namespace Services.Interfaces
{
    public interface IAppointmentService
    {
        Task BookAppointmentAsync(
           AddAppointmentDto dto);

        Task CancelBookingAsync(
            int appointmentId);

        Task<IEnumerable<AppointmentResponseDto>>
            GetAllAppointmentsAsync();

        Task<List<Dictionary<string, object?>>>
            GetAppointmentsSpecificDocAsync(
                int doctorCode);

        Task<List<Dictionary<string, object?>>>
            GetConsolidatedViewAsync();

        Task<List<Dictionary<string, object?>>>
            GetDocMoreAppointmentsAsync();

        Task<List<Dictionary<string, object?>>>
            GetConsultationRevenueAsync();

        Task<List<Dictionary<string, object?>>>
            GetUpcomingAppointmentsAsync();

        Task<List<Dictionary<string, object?>>>
            GetSameDoctorSameDayAppointmentsAsync();
    }
}
