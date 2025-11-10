using System.Text.Json.Serialization;
using DoctorRoutePlanner.Helpers; // <-- Add this line

namespace DoctorRoutePlanner.Models
{
    public class Appointment
    {
        public Patient Patient { get; set; }

        [JsonConverter(typeof(TimeSpanConverter))] // <-- Add this attribute
        public TimeSpan TimeWindowStart { get; set; }

        [JsonConverter(typeof(TimeSpanConverter))] // <-- Add this attribute
        public TimeSpan TimeWindowEnd { get; set; }
        
        public int DurationMinutes { get; set; }
    }
}