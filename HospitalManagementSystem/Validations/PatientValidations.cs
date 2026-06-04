using HospitalManagementSystem.DTO_s.PatientDtos;
using System.Text.RegularExpressions;

namespace Validations
{
    public class PatientValidations
    {

        public static void ValidateAdd(CreatePatientDto dto)
        {
            // Full Name Validation
            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                throw new Exception("Full Name is required.");
            }

            if (dto.FullName.Length < 3)
            {
                throw new Exception("Full Name must contain at least 3 characters.");
            }

            // DOB Validation
            if (dto.DOB >DateOnly.FromDateTime(DateTime.Now))
            {
                throw new Exception("DOB cannot be a future date.");
            }

            

            // Gender Validation
            string[] validGenders = { "Male", "Female", "Other" };

            if (!validGenders.Contains(dto.Gender))
            {
                throw new Exception("Invalid gender.");
            }

            // Phone Validation
            if (string.IsNullOrWhiteSpace(dto.Phone))
            {
                throw new Exception("Phone number is required.");
            }

            if (!Regex.IsMatch(dto.Phone, @"^[0-9]{10}$"))
            {
                throw new Exception("Phone number must contain exactly 10 digits.");
            }

            // Email Validation
            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                if (!Regex.IsMatch(dto.Email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    throw new Exception("Invalid email format.");
                }
            }
        }

        public static void ValidateUpdate(UpdatePatientDto dto)
        {
            // Full Name
            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                throw new Exception(
                    "Full Name is required.");
            }

            if (dto.FullName.Length < 3)
            {
                throw new Exception(
                    "Full Name must contain at least 3 characters.");
            }

            // Name should contain only alphabets
            if (!Regex.IsMatch(dto.FullName, @"^[a-zA-Z\s]+$"))
            {
                throw new Exception(
                    "Name should contain only alphabets.");
            }

           

            // Gender Validation
            string[] validGenders =
            {
                "Male",
                "Female",
                "Other"
            };

            if (!validGenders.Contains(dto.Gender))
            {
                throw new Exception(
                    "Invalid Gender.");
            }

            // Phone Validation
            if (string.IsNullOrWhiteSpace(dto.Phone))
            {
                throw new Exception(
                    "Phone number is required.");
            }

            if (!Regex.IsMatch(dto.Phone, @"^[0-9]{10}$"))
            {
                throw new Exception(
                    "Phone number must contain exactly 10 digits.");
            }

            // Email Validation
            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                if (!Regex.IsMatch(
                    dto.Email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    throw new Exception(
                        "Invalid email format.");
                }
            }
        }

    }
}
