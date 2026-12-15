using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace aspnetWebApp.Models;

public class ApplicationUser : IdentityUser
{
    [MaxLength(100)]
    public string DisplayName { get; set; } = "";

    [DataType(DataType.Date)]
    public DateTime? BirthDate { get; set; }

    [MaxLength(1000)]
    public string? Bio { get; set; }
}