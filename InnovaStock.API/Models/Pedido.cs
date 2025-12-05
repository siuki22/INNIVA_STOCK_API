using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace InnovaStock.API.Models
{
    [Table("pedido")]
    public class Pedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_pedido")]
        public int IdPedido { get; set; }

        [Column("fecha_pedido")]
        public DateTime FechaPedido { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        [Column("cantidad")]
        public int Cantidad { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("estado")]
        public string Estado { get; set; }// = "Pendiente";

        [Column("id_articulo")]
        public int IdArticulo { get; set; }

        [Column("id_empleado")]
        public int IdEmpleado { get; set; }

        [ForeignKey("IdArticulo")]
        [JsonIgnore]  // Esto oculta el objeto completo en Swagger
        public virtual Articulo? Articulo { get; set; }

        [ForeignKey("IdEmpleado")]
        [JsonIgnore]  // Esto oculta el objeto completo en Swagger
        public virtual Empleado? Empleado { get; set; }
    }
}