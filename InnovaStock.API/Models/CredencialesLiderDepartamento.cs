using System.ComponentModel.DataAnnotations;

namespace InnovaStock.API.Models
{
    public class CredencialesLiderDepartamento
    {
        [Required]
        public string? Usuario { get; set; }

        [Required]
        public string? Contrasena { get; set; }
    }
}
