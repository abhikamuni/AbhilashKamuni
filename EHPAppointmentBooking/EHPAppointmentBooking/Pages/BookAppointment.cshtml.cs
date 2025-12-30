using EHPAppointmentBooking.Models;
using EHRAppointmentBooking.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EHRAppointmentBooking.Pages
{
    public class BookAppointmentModel : PageModel
    {
        private readonly EhrDbContext _context;

        public BookAppointmentModel(EhrDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public List<SelectListItem> Doctors { get; set; } = new();
        public List<SelectListItem> AppointmentTypes { get; set; } = new();
        public List<SelectListItem> Slots { get; set; } = new();

        public Appointment? ConfirmedAppointment { get; set; }
        public Doctor? ConfirmedDoctor { get; set; }

        public class InputModel
        {
            [Required]
            [Display(Name = "Doctor")]
            public int DoctorID { get; set; }

            [Required]
            [Display(Name = "Appointment Type")]
            public string AppointmentType { get; set; } = string.Empty;

            [Required]
            [Display(Name = "Slot")]
            public DateTime AppointmentDate { get; set; }
        }

        public async Task OnGetAsync()
        {
            Doctors = await _context.Doctors
                .Select(d => new SelectListItem { Value = d.DoctorID.ToString(), Text = $"{d.FirstName} {d.LastName} ({d.Specialty})" })
                .ToListAsync();

            AppointmentTypes = new List<SelectListItem>
            {
                new() { Value = "Annual checkup", Text = "Annual checkup" },
                new() { Value = "Child vaccination", Text = "Child vaccination" },
                new() { Value = "Knee pain evaluation", Text = "Knee pain evaluation" },
                new() { Value = "Headache consultation", Text = "Headache consultation" },
                new() { Value = "Skin rash follow-up", Text = "Skin rash follow-up" },
                new() { Value = "Cancer screening", Text = "Cancer screening" },
                new() { Value = "Routine physical", Text = "Routine physical" },
                new() { Value = "Mental health check-in", Text = "Mental health check-in" },
                new() { Value = "X-ray review", Text = "X-ray review" },
                new() { Value = "Thyroid function test", Text = "Thyroid function test" }
            };

            var now = DateTime.Now;
            Slots = new List<SelectListItem>
            {
                new() { Value = now.AddHours(1).ToString("o"), Text = now.AddHours(1).ToString("hh:mm tt") },
                new() { Value = now.AddHours(2).ToString("o"), Text = now.AddHours(2).ToString("hh:mm tt") },
                new() { Value = now.AddHours(3).ToString("o"), Text = now.AddHours(3).ToString("hh:mm tt") }
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC InsertAppointment @PatientID, @DoctorID, @AppointmentDate, @AppointmentType",
                new Microsoft.Data.SqlClient.SqlParameter("@PatientID", 1),
                new Microsoft.Data.SqlClient.SqlParameter("@DoctorID", Input.DoctorID),
                new Microsoft.Data.SqlClient.SqlParameter("@AppointmentDate", Input.AppointmentDate),
                new Microsoft.Data.SqlClient.SqlParameter("@AppointmentType", Input.AppointmentType)
            );

            var latestAppt = await _context.Appointments
                .OrderByDescending(a => a.AppointmentID)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync();

            ConfirmedAppointment = latestAppt;
            ConfirmedDoctor = latestAppt?.Doctor;

            await OnGetAsync();
            return Page();
        }
    }
}
