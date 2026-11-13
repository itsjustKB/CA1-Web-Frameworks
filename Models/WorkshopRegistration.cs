// necessary for using validation attributes
using System.ComponentModel.DataAnnotations;

// identification of where the class belongs 
namespace WorkshopRegistration.Models;

// this method creates a new class
public class WorkshopRegistration
{
    /*
    This feild stores a users name, while preventing
    empty names and limiting the string length to 
    around 50
    */
  [Required(ErrorMessage = "Please enter your first name.")] // Required - Prevents an empty feild
  [StringLength(50)]
  // {get; set;} - allows another part of the application to collect and alter the property value
  public string FirstName { get; set;} = string.Empty;     

    /*
    This feild stores a users age, while limiting the
    nurmical value between 1 and 120
    */
  [Range(1, 120, ErrorMessage = "Please enter a valid age.")] // Range - Restricts the premitted numerical value
  public int Age { get; set; }

    /*
    This feild stores a selected workshop
    */
  [Required(ErrorMessage = "Please select a workshop.")]
  public string Workshop { get; set;} = string.Empty;

  /*
    This feild stores a users if they need a laptop
    e.g. "does user require a laptop?" Y/N
    */
  public bool RequiresLaptop { get; set; }
}