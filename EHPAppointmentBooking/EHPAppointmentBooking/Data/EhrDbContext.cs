using EHPAppointmentBooking.Models;
using Microsoft.EntityFrameworkCore;



namespace EHRAppointmentBooking.Data
{
    // DbContext acts as the main bridge between the application and the database
    // It manages database connections, queries, and saves data
    public class EhrDbContext : DbContext
    {
        // Constructor that receives database configuration options
        // These options are provided from Program.cs (connection string, provider, etc.)
        public EhrDbContext(DbContextOptions<EhrDbContext> options) : base(options) { }

        // DbSet represents a table in the database
        // This table will store Doctor records
        public DbSet<Doctor> Doctors { get; set; }

        // DbSet for Appointment table
        // Each record represents a scheduled appointment
        public DbSet<Appointment> Appointments { get; set; }

        // This method is used to configure the database model
        // It runs when the database is being created or updated
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Defines the relationship between Appointment and Doctor
            // One Doctor can have many Appointments, => is called the lambda operator in C#.
            // It means “goes to” or “maps to”
            // Each Appointment belongs to exactly one Doctor
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)              // Appointment has one Doctor
                .WithMany(d => d.Appointments)      // Doctor has many Appointments
                .HasForeignKey(a => a.DoctorID);    // Foreign key column in Appointment table

            // Seed initial doctor data into the database
            // This data is automatically inserted when the database is created or migrated
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { DoctorID = 1, FirstName = "Alice", LastName = "Smith", Specialty = "General", Email = "alice@example.com", Phone = "123-456-7890" },
                new Doctor { DoctorID = 2, FirstName = "Bob", LastName = "Johnson", Specialty = "Pediatrics", Email = "bob@example.com", Phone = "234-567-8901" },
                new Doctor { DoctorID = 3, FirstName = "Carol", LastName = "Davis", Specialty = "Orthopedics", Email = "carol@example.com", Phone = "345-678-9012" },
                new Doctor { DoctorID = 4, FirstName = "David", LastName = "Wilson", Specialty = "Neurology", Email = "david@example.com", Phone = "456-789-0123" },
                new Doctor { DoctorID = 5, FirstName = "Eve", LastName = "Martinez", Specialty = "Dermatology", Email = "eve@example.com", Phone = "567-890-1234" },
                new Doctor { DoctorID = 6, FirstName = "Frank", LastName = "Anderson", Specialty = "Oncology", Email = "frank@example.com", Phone = "678-901-2345" },
                new Doctor { DoctorID = 7, FirstName = "Grace", LastName = "Thomas", Specialty = "General", Email = "grace@example.com", Phone = "789-012-3456" },
                new Doctor { DoctorID = 8, FirstName = "Henry", LastName = "Taylor", Specialty = "Psychiatry", Email = "henry@example.com", Phone = "890-123-4567" },
                new Doctor { DoctorID = 9, FirstName = "Ivy", LastName = "Moore", Specialty = "Radiology", Email = "ivy@example.com", Phone = "901-234-5678" },
                new Doctor { DoctorID = 10, FirstName = "Jack", LastName = "Jackson", Specialty = "Endocrinology", Email = "jack@example.com", Phone = "012-345-6789" }
            );
        }
    }
}
