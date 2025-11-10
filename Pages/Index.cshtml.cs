using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using DoctorRoutePlanner.Models;

namespace DoctorRoutePlanner.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public IFormFile JsonFile { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (JsonFile == null || JsonFile.Length == 0)
            {
                ModelState.AddModelError("JsonFile", "Please select a JSON file to upload.");
                return Page();
            }

            using var memoryStream = new MemoryStream();
            await JsonFile.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var scheduleRequest = await JsonSerializer.DeserializeAsync<ScheduleRequest>(memoryStream, options);

                if (scheduleRequest != null)
                {
                    TempData["ScheduleRequest"] = JsonSerializer.Serialize(scheduleRequest);
                    return RedirectToPage("/Schedule");
                }
            }
            catch (JsonException ex)
            {
                 // If the JSON is invalid, show an error to the user
                 ModelState.AddModelError(string.Empty, $"The JSON file is invalid. Please check its format. Details: {ex.Message}");
                 return Page();
            }

            ModelState.AddModelError(string.Empty, "The provided JSON file could not be processed.");
            return Page();
        }
    }
}