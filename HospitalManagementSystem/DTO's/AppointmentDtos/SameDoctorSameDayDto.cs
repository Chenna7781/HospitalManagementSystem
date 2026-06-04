namespace HospitalManagementSystem.DTO_s.AppointmentDtos
{
    public class SameDoctorSameDayDto
    {
        public string DoctorName { get; set; }

        public DateTime AppointmentDay { get; set; }

        public int TotalBookings { get; set; }

    }
}
