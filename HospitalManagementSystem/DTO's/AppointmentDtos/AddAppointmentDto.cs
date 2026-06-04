namespace HospitalManagementSystem.DTO_s.AppointmentDtos
{
    public class AddAppointmentDto
    {
        public int PatientCode { get; set; }

        public int DoctorCode { get; set; }

        public DateTime AppointmentDate { get; set; }
    }
}
