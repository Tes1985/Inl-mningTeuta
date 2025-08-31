using System.ComponentModel.DataAnnotations;

namespace uppgift.ViewModels;

public class EntryPostViewModel
{
    [Required]
    [MaxLength(25, ErrorMessage = "Titel får endast vara 25 tecken!!")]
    [MinLength(1, ErrorMessage = "Titel måste vara minst 1 tecken!!")]
    public string Object { get; set; } = "";
}
