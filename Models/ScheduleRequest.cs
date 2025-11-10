using DoctorRoutePlanner.Models;

// This namespace makes it available to the rest of the application.
namespace DoctorRoutePlanner.Models
{
    public class ScheduleRequest
    {
        public DoctorHome DoctorHome { get; set; }
        public List<Appointment> Appointments { get; set; }
    }
}