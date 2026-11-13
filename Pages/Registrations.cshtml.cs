using System.Text.Json;                                                         // Converts reigistarion object to JSON
using Microsoft.AspNetCore.Mvc.RazorPages;                                      // Provides Razor Pages functionality
using Registration = global::WorkshopRegistration.Models.WorkshopRegistration;  // Allows me to use registration class.

// identification of where the class belongs
namespace WorkshopRegistration.Pages;

/*
this code creates a collection of objects,
loads the saved registration when it is opened,
Checks if file exits, reads the file, converts 
JSON line in the file back into C#, then adds 
the retrieved objects back into the collection
*/

// this method creates a new class
public class RegistrationModel : PageModel
{
    private readonly IWebHostEnvironment _environment;

    public RegistrationModel(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    //1 Creates a collection capable of holding multiple registration objects.
    public List<Registration> Registrations { get; set; }
        = new();

     public string? ReadError { get; set; }

     //2 Loads the saved registrations when the organiser opens the page.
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

        //3 Checks whether the registration file exists.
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

                //4 Converts each JSON line back into a C# registration object.
                var registration =
                    JsonSerializer.Deserialize<Registration>(line);

                //5 Adds the retrieved object to the collection.    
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