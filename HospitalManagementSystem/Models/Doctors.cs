namespace Models
{
    public class Doctors
    {
        public int DoctorCode { get; set; }
        public required string FullName { get; set; }
        public required string Specialization { get; set; }
        public string Phone { get; set; }
        public decimal ConsultationFee { get; set; }
        public required string IsAvailable { get; set; }
    }
}
