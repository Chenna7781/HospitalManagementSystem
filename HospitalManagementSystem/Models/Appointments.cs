namespace Models
{
    public class Appointments
    {
        public int AppointmentId { get; set; }
        public int PatientCode { get; set; }
        public int DoctorCode { get; set; }
        public DateTime AppointmentDate { get; set; }
        public required string Status { get; set; }
        public  DateTime? CancelledAt { get; set; }
    }
}
