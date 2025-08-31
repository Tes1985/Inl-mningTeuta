using System.ComponentModel.DataAnnotations;

namespace uppgift.ViewModels;

public class UserRegisterViewModel
{
    [Required]
    public string FirstName { get; set; } = "";

    [Required]
    public string LastName { get; set; } = "";

    [Required]
    [EmailAddress]
    [MaxLength(50)]
    public string Email { get; set; } = "";

    [Required]
    [MaxLength(30)]
    public string UserName { get; set; } = "";

    [Required]
    [MinLength(7)]
    [MaxLength(20)]
    public string Password { get; set; } = "";
}
