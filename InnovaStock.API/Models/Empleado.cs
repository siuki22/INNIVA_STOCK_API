
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InnovaStock.API.Models
{
    [Table("empleado")]
    public class Empleado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_empleado")]
        public int IdEmpleado { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nombre")]
        public string? Nombre { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("usuario")]
        public string? Usuario { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("contrasena")]
        public string? Contrasena { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("cargo")]
        public string? Cargo { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("estado")]
        public string? Estado { get; set; } //= "Activo";
    }
}