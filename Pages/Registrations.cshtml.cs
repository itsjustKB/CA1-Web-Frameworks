using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Registration = global::WorkshopRegistration.Models.WorkshopRegistration;

namespace WorkshopRegistration.Pages;

public class RegistrationModel : PageModel
{
    private readonly IWebHostEnvironment _environment;

    public RegistrationModel(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public List<Registration> Registrations { get; set; }
        = new();

     public string? ReadError { get; set; }

     public async Task OnGetAsync()
    {
        string folderPath = Path.Combine(
            _environment.ContentRootPath,
            "App_Data"
        );

        string filePath = Path.Combine(
            folderPath,
            "registrations.jsonl"
        ); 

        if (!System.IO.File.Exists(filePath))
        {
            return;
        }

        try
        {
            string[] lines =
                await System.IO.File.ReadAllLinesAsync(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var registration =
                    JsonSerializer.Deserialize<Registration>(line);

                if (registration != null)
                {
                    Registrations.Add(registration);
                }
            }
        }
        catch (IOException)
        {
            ReadError = "Unable to read the saved registrations.";
        }
        catch (JsonException)
        {
            ReadError = "The registration file contains invalid JSON.";
        }  
    }    
}