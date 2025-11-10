namespace DoctorRoutePlanner.Services
{
    public interface IRoutingService
    {
        double CalculateTravelTimeMinutes(double startLat, double startLon, double endLat, double endLon);
    }
}