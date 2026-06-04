namespace HospitalManagementSystem.DTO_s.PatientDtos
{
    public class CreatePatientDto
    {
        //we created this DTO so that client shouldn't send SystemGenerated Fields
        public required string FullName { get; set; }
        public DateOnly DOB { get; set; }
        public required string Gender { get; set; }
        public string Phone { get; set; }
        public required string Email { get; set; }
    }
}
