namespace HospitalManagementSystem.DTO_s.PatientDtos
{
    public class PatientResposeDto
    {
        public int PatientCode { get; set; }
        public required string FullName { get; set; }
        public DateOnly DOB { get; set; }
        public required string Gender { get; set; }
        public string Phone { get; set; }
        public required string Email { get; set; }
        public bool IsActive { get; set; }

        public int Age { get; set; }
    }
}
