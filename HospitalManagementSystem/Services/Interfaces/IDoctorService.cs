using HospitalManagementSystem.DTO_s.DoctorDtos;

namespace Services.Interfaces
{
    public interface IDoctorService
    {
        Task AddDoctorAsync(AddDoctorDto dto);

        Task UpdateAvailabilityAsync(
        int doctorCode,
        UpdateDoctorDto dto);

        Task<IEnumerable<DoctorResponseDto>>
            GetAllDoctorsAsync();

        Task<IEnumerable<DoctorResponseDto>>
            GetDoctorsBySpecializationAsync(
                string specialization);
    }
}
