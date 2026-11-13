using System.Text.Json;                                                // Converts reigistarion object to JSON
using Microsoft.AspNetCore.Mvc;                                        // Provides MVC and action functionality
using Microsoft.AspNetCore.Mvc.RazorPages;                             // Provides Razor Pages functionality
using Registration = WorkshopRegistration.Models.WorkshopRegistration; // Allows me to use registration class.

// identification of where the class belongs
namespace WorkshopRegistration.Pages;

// this method creates a new class
public class IndexModel : PageModel
{
    private readonly IWebHostEnvironment _environment;

    public IndexModel(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [BindProperty]  // tells ASP.NET to bind submitted values to the propety
    public Registration Input { get; set; } = new();
    public Registration? SubmittedRegistration { get; set;}

    public async Task<IActionResult> OnPostAsync()
    {
        // 1 Validates the submitted information
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // 2 Creates a registartion object
        var registartion = new Registration
        {
            FirstName = Input.FirstName,
            Age = Input.Age,
            Workshop = Input.Workshop,
            RequiresLaptop = Input.RequiresLaptop
        };

        // 3 Chooses a folder for the saved information
        string folderPath = Path.Combine(
            _environment.ContentRootPath,
            "App_Data"
        );

        Directory.CreateDirectory(folderPath);

        // 4 Specifying the file name
        string filePath = Path.Combine(
            folderPath,
            "registrations.jsonl"
        );

        try
        {
        // 5 Convert the objects to JSON.
        string json = JsonSerializer.Serialize(registartion);

        // 6 Append the JSON to the file
        await System.IO.File.AppendAllTextAsync(
            filePath,
            json + Environment.NewLine
        );

        // 7 Prepare the confirmation.
        SubmittedRegistration = registartion;

        ModelState.Clear();
        Input = new Registration();

        return Page(); 

        }
        catch (IOException)
        {
            ModelState.AddModelError(
                string.Empty,
                "The registration could not be saved. Please try again."
            );

            return Page();
        }
        catch (UnauthorizedAccessException)
        {
            ModelState.AddModelError(
                string.Empty,
                "The application does not have permission to save the registration."
            );

            return Page(); 
        }
    }
}
