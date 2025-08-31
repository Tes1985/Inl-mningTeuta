using System;
using System.ComponentModel.DataAnnotations;

namespace uppgift.ViewModels;

public class UserLoginViewModel
{
    [Required]
    [MaxLength(30)]
    public string UserName { get; set; } = "";

    [Required]
    [MinLength(7)]
    [MaxLength(20)]
    public string Password { get; set; } = "";
}
