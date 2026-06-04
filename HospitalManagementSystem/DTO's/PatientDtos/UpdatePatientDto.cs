namespace HospitalManagementSystem.DTO_s.PatientDtos
{
    public class UpdatePatientDto
    {
        public int PatientCode { get; set; }
        public required string FullName { get; set; }
        public required string Gender { get; set; }
        public string Phone { get; set; }
        public required string Email { get; set; }
    }
}
