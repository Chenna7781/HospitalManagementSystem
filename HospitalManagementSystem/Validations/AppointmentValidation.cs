using HospitalManagementSystem.DTO_s.AppointmentDtos;

namespace Validations
{
    public class AppointmentValidation
    {
        public static void Validate(
            AddAppointmentDto dto)
        {
            if (dto.PatientCode <= 0)
            {
                throw new Exception(
                    "Invalid Patient Code.");
            }

            if (dto.DoctorCode <= 0)
            {
                throw new Exception(
                    "Invalid Doctor Code.");
            }

            if (dto.AppointmentDate
                < DateTime.Now)
            {
                throw new Exception(
                    "Appointment date cannot be past date.");
            }
        }

    }
}
