using System.ComponentModel.DataAnnotations;

namespace InnovaStock.API.Models
{
    public class CredencialesLiderDepartamento
    {
        [Required]/*
        [Required(ErrorMessage = "El usuario es requerido")]
        [StringLength(50, ErrorMessage = "El usuario no puede exceder 50 caracteres")]*/
        public string? Usuario { get; set; }

        [Required]
        /*[Required(ErrorMessage = "La contraseña es requerida")]
        [StringLength(100, ErrorMessage = "La contraseña no puede exceder 100 caracteres")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]*/
        public string? Contrasena { get; set; }
    }
}
