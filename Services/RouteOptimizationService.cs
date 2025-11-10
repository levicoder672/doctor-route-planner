using DoctorRoutePlanner.Models;

namespace DoctorRoutePlanner.Services
{
    public class RouteOptimizationService
    {
        private readonly IRoutingService _routingService;

        public RouteOptimizationService(IRoutingService routingService)
        {
            _routingService = routingService;
        }

        public List<RoutePoint> GenerateSchedule(DoctorHome home, List<Appointment> appointments)
        {
            var scheduledRoute = new List<RoutePoint>();
            var remainingAppointments = new List<Appointment>(appointments);

            var currentLocation = new { Latitude = home.Latitude, Longitude = home.Longitude };
            // Let's start the day at a reasonable time, e.g., 8:00 AM
            var currentTime = new TimeSpan(8, 0, 0); 

            scheduledRoute.Add(new RoutePoint { Name = "Home", Latitude = home.Latitude, Longitude = home.Longitude, EndTime = currentTime });

            while (remainingAppointments.Count > 0)
            {
                Appointment bestAppointment = null;
                // --- LOGIC CHANGE ---
                // Instead of tracking the best travel time, we'll track the earliest possible start time for the next appointment.
                var bestStartTime = TimeSpan.MaxValue;

                foreach (var appointment in remainingAppointments)
                {
                    var travelTime = _routingService.CalculateTravelTimeMinutes(currentLocation.Latitude, currentLocation.Longitude, appointment.Patient.Latitude, appointment.Patient.Longitude);
                    var arrivalTime = currentTime.Add(TimeSpan.FromMinutes(travelTime));

                    // Check if we can arrive before the patient's time window closes
                    if (arrivalTime <= appointment.TimeWindowEnd)
                    {
                        // Calculate the actual start time (we might have to wait if we arrive early)
                        var potentialStartTime = arrivalTime < appointment.TimeWindowStart ? appointment.TimeWindowStart : arrivalTime;

                        // --- LOGIC CHANGE ---
                        // If this appointment can start earlier than the best one we've found so far, it's our new best choice.
                        if (potentialStartTime < bestStartTime)
                        {
                            bestStartTime = potentialStartTime;
                            bestAppointment = appointment;
                        }
                    }
                }

                if (bestAppointment != null)
                {
                    // Recalculate the details for the chosen best appointment
                    var travelTime = _routingService.CalculateTravelTimeMinutes(currentLocation.Latitude, currentLocation.Longitude, bestAppointment.Patient.Latitude, bestAppointment.Patient.Longitude);
                    var arrivalTime = currentTime.Add(TimeSpan.FromMinutes(travelTime));
                    // The start time is the later of arrival time or window start
                    var startTime = arrivalTime < bestAppointment.TimeWindowStart ? bestAppointment.TimeWindowStart : arrivalTime;
                    var endTime = startTime.Add(TimeSpan.FromMinutes(bestAppointment.DurationMinutes));
                    var waitTime = (int)(startTime - arrivalTime).TotalMinutes;

                    scheduledRoute.Add(new RoutePoint
                    {
                        Name = bestAppointment.Patient.Name,
                        Latitude = bestAppointment.Patient.Latitude,
                        Longitude = bestAppointment.Patient.Longitude,
                        ArrivalTime = arrivalTime,
                        StartTime = startTime,
                        EndTime = endTime,
                        WaitTimeMinutes = waitTime > 0 ? waitTime : 0
                    });

                    // Update our state for the next iteration
                    currentTime = endTime;
                    currentLocation = new { Latitude = bestAppointment.Patient.Latitude, Longitude = bestAppointment.Patient.Longitude };
                    remainingAppointments.Remove(bestAppointment);
                }
                else
                {
                    // If bestAppointment is null, it means we cannot schedule any of the remaining appointments.
                    break;
                }
            }

            // Finally, calculate the travel time back home
            var travelTimeToHome = _routingService.CalculateTravelTimeMinutes(currentLocation.Latitude, currentLocation.Longitude, home.Latitude, home.Longitude);
            var arrivalAtHome = currentTime.Add(TimeSpan.FromMinutes(travelTimeToHome));
            
            scheduledRoute.Add(new RoutePoint { Name = "Home", Latitude = home.Latitude, Longitude = home.Longitude, ArrivalTime = arrivalAtHome });

            return scheduledRoute;
        }
    }
}