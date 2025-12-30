namespace EHPAppointmentBooking.Models
{
    public class Doctor
    {
        // Unique identifier for the doctor (Primary Key)
        public int DoctorID { get; set; }

        // Doctor's first name (cannot be null, default is empty string)
        public string FirstName { get; set; } = string.Empty;

        // Doctor's last name (cannot be null, default is empty string)
        public string LastName { get; set; } = string.Empty;

        // The '?' means this value is OPTIONAL (can be null in the database)
        // Used when the information is not mandatory
        public string? Specialty { get; set; }

        // Nullable string – doctor may or may not have provided an email
        public string? Email { get; set; }

        // Nullable string – phone number is optional
        public string? Phone { get; set; }

        // ICollection represents a collection (list) of related records
        // One Doctor can have MANY Appointments (One-to-Many relationship)
        // EF Core uses this to link Doctor -> Appointment table
        // This is called a Navigation Property
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }

}
