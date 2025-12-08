using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace InnovaStock.API.Models
{
    [Table("alerta")]
    public class Alerta
    {
        [Key]
        [Column("id_alerta")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? IdAlerta { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("tipo")]
        public string? Tipo { get; set; }

        [Required]
        [MaxLength(300)]
        [Column("mensaje")]
        public string? Mensaje { get; set; }

        [Column("fecha")]
        public DateTime? Fecha { get; set; } = DateTime.Now;

        [Column("id_articulo")]
        public int? IdArticulo { get; set; }

        [ForeignKey("IdArticulo")]
        [JsonIgnore]  // Esto oculta el objeto completo en Swagger

        public virtual Articulo? Articulo { get; set; }
    }
}