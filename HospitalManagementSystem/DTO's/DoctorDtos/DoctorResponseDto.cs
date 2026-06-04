namespace HospitalManagementSystem.DTO_s.DoctorDtos
{
    public class DoctorResponseDto
    {
        public string FullName { get; set; }

        public string Specialization { get; set; }

        public string Phone { get; set; }

        public decimal ConsultationFee { get; set; }

        public string IsAvailable { get; set; }
    }
}
