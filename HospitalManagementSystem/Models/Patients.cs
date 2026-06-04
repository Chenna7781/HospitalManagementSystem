namespace Models
{
    public class Patients
    {
        public int PatientCode { get; set; }
        public required string FullName { get; set; }
        public DateOnly DOB { get; set; }
        public required string Gender { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }

        public int Age
        {
            get
            {
                int age =
                    DateTime.Now.Year - DOB.Year;

                if (DateOnly.FromDateTime(DateTime.Now)< DOB.AddYears(age))
                {
                    age--;
                }

                return age;
            }
        }
    }
}
