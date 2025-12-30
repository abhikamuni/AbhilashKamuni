namespace EHPAppointmentBooking.Models
{
    public class Appointment
    {
        // Primary key – uniquely identifies each appointment
        public int AppointmentID { get; set; }

        // Foreign key – identifies which patient this appointment belongs to
        // (In this demo, this may be fixed or hardcoded)
        public int PatientID { get; set; }

        // Foreign key – links this appointment to a specific doctor
        public int DoctorID { get; set; }

        // Date and time when the appointment is scheduled
        public DateTime AppointmentDate { get; set; }

        // Type of appointment (e.g., Consultation, Follow-up, Checkup)
        // Initialized with empty string to avoid null values
        public string AppointmentType { get; set; } = string.Empty;

        // Current status of the appointment (Booked, Cancelled, Completed, etc.)
        // Default value is set to "Booked"
        public string Status { get; set; } = "Booked";

        // Stores when the appointment record was created
        // Automatically set to current UTC time
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation property
        // Links this appointment to its related Doctor entity
        // Allows access like: appointment.Doctor.FirstName
        public Doctor Doctor { get; set; } = null!;
    }

}
