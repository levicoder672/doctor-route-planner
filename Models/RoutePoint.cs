namespace DoctorRoutePlanner.Models
{
    public class RoutePoint
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int WaitTimeMinutes { get; set; }
    }
}