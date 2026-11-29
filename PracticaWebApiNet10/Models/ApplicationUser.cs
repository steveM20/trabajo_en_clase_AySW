using Microsoft.AspNetCore.Identity;

namespace PracticaWebApiNet10.Models;

public class ApplicationUser : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
}
