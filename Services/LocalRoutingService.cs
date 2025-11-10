namespace DoctorRoutePlanner.Services
{
    public class LocalRoutingService : IRoutingService
    {
        private const double AverageSpeedKph = 40; // Average speed in kilometers per hour

        public double CalculateTravelTimeMinutes(double startLat, double startLon, double endLat, double endLon)
        {
            var distance = CalculateDistance(startLat, startLon, endLat, endLon);
            return (distance / AverageSpeedKph) * 60;
        }

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            var R = 6371; // Radius of the Earth in kilometers
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private double ToRadians(double angle)
        {
            return Math.PI * angle / 180.0;
        }
    }
}