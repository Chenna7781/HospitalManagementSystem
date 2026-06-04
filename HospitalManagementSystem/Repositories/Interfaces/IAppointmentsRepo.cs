using Models;
using System.Data;

namespace Repositories.Interfaces
{
    public interface IAppointmentsRepo
    {
        Task BookAppointmentAsync(
            Appointments appointment);

        Task CancelBookingAsync(
            int appointmentId);

        Task<IEnumerable<Appointments>>
            GetAllAppointmentsAsync();

        Task<DataTable>
            GetAppointmentsSpecificDocAsync(
                int doctorCode);

        Task<DataTable>
            GetConsolidatedViewAsync();

        Task<DataTable>
            GetDocMoreAppointmentsAsync();

        Task<DataTable>
            GetConsultationRevenueAsync();

        Task<DataTable>
            GetUpcomingAppointmentsAsync();

        Task<DataTable>
            GetSameDoctorSameDayAppointmentsAsync();
    }
}
