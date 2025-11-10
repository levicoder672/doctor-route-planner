using Microsoft.AspNetCore.Mvc.RazorPages;
using DoctorRoutePlanner.Models; // This 'using' is key
using DoctorRoutePlanner.Services;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace DoctorRoutePlanner.Pages
{
    public class ScheduleModel : PageModel
    {
        private readonly RouteOptimizationService _routeOptimizationService;

        public ScheduleModel(RouteOptimizationService routeOptimizationService)
        {
            _routeOptimizationService = routeOptimizationService;
        }

        public ScheduleViewModel Schedule { get; set; }

        public IActionResult OnGet()
        {
            if (TempData["ScheduleRequest"] is string scheduleRequestJson)
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                // The fix is here: We no longer reference IndexModel.
                var scheduleRequest = JsonSerializer.Deserialize<ScheduleRequest>(scheduleRequestJson, options);
                
                if (scheduleRequest != null && scheduleRequest.DoctorHome != null && scheduleRequest.Appointments != null)
                {
                    var scheduledRoute = _routeOptimizationService.GenerateSchedule(scheduleRequest.DoctorHome, scheduleRequest.Appointments);
                    Schedule = new ScheduleViewModel { ScheduledRoute = scheduledRoute };
                }
            }
            
            if (Schedule == null)
            {
                // Redirect if TempData is missing or data is invalid
                return RedirectToPage("/Index");
            }

            return Page();
        }
    }
}