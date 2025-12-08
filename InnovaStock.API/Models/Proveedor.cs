using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InnovaStock.API.Models
{
    [Table("proveedor")]
    public class Proveedor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_proveedor")]
        public int? IdProveedor { get; set; }

        [Required]
        [MaxLength(150)]
        [Column("nombre")]
        public string? Nombre { get; set; }

        [MaxLength(20)]
        [Column("telefono")]
        public string? Telefono { get; set; }

        [MaxLength(150)]
        [EmailAddress]
        [Column("correo")]
        public string? Correo { get; set; }

        [Required]
        [MaxLength(15)]
        [Column("estado")]
        public string? Estado { get; set; }// = "Activo";



    }
}
