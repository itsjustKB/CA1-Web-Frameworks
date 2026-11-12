using System.Text.Json;                    // Converts reigistarion object to JSON
using Microsoft.AspNetCore.Mvc;            // Provides MVC and action functionality
using Microsoft.AspNetCore.Mvc.RazorPages; // Provides Razor Pages functionality
using WorkshopRegistration.Pages;          // Allows me to use the registration class.

// identification of where the class belongs
namespace WorkshopRegistration.Pages;

public class IndexModel : PageModel
{
    public void OnGet()
    {

    }
}
