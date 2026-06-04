using Models;

namespace Repositories.Interfaces
{
    public interface IDoctorRepo
    {
        Task AddDoctorAsync(Doctors doctors);

        Task UpdateAvailabilityAsync(
            int doctorCode,
            string isAvailable);

        Task<IEnumerable<Doctors>>
            GetAllDoctorsAsync();

        Task<IEnumerable<Doctors>>
            GetDoctorsBySpecializationAsync(
                string specialization);
    }
}
