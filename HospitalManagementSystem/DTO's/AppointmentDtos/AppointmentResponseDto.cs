namespace HospitalManagementSystem.DTO_s.AppointmentDtos
{
    public class AppointmentResponseDto
    {
        public int AppointmentId { get; set; }

        //public string PatientName { get; set; }

        //public string DoctorName { get; set; }

        //public string Specialization { get; set; }

        public DateTime? AppointmentDate { get; set; }

        public string Status { get; set; }

        //public decimal ConsultationFee { get; set; }
    }
}
