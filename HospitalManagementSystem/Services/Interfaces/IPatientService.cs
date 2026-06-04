
using HospitalManagementSystem.DTO_s.PatientDtos;

namespace Services.Interfaces
{
    public interface IPatientService
    {

       
            Task AddPatientAsync(CreatePatientDto dto);

            Task<IEnumerable<PatientResposeDto>>
                GetAllPatientsAsync();

            Task UpdatePatientAsync(
                UpdatePatientDto dto);

            Task DeletePatientAsync(int id);
        }
    
}
