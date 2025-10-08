using Microsoft.AspNetCore.Identity;

namespace Recetas_Cocina_API.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string? Nombre { get; set; }
    }
}
