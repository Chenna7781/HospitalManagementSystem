using System.Text.RegularExpressions;
using HospitalManagementSystem.DTO_s.DoctorDtos;

namespace Validations
{
    public class DoctorValidation
    {
        public static void AddValidate(AddDoctorDto dto)
        {
            // Full Name
            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                throw new Exception(
                    "Doctor name is required.");
            }

            if (dto.FullName.Length < 3)
            {
                throw new Exception(
                    "Doctor name must contain at least 3 characters.");
            }

            // Specialization
            if (string.IsNullOrWhiteSpace(dto.Specialization))
            {
                throw new Exception(
                    "Specialization is required.");
            }

            // Phone
            if (!Regex.IsMatch(dto.Phone, @"^[0-9]{10}$"))
            {
                throw new Exception(
                    "Phone number must contain exactly 10 digits.");
            }

            // Fee
            if (dto.ConsultationFee <= 0)
            {
                throw new Exception(
                    "Consultation fee must be greater than zero.");
            }

            
        }

        public static void ValidateAvailability(
    string availability)
        {
            string[] status =
            {
        "Available",
        "Unavailable",
        "Busy",
        "On Leave"
    };

            if (!status.Contains(availability))
            {
                throw new Exception(
                    "Invalid availability status.");
            }
        }
    }
}
