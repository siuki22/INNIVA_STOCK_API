using InnovaStock.API.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace InnovaStock.API.Models
{
    [Table("articulo")]
    public class Articulo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[JsonIgnore]  // Esto oculta el objeto completo en Swagger
        [Column("id_articulo")]
        public int IdArticulo { get; set; }

        [Required]
        [StringLength(150)]
        [Column("nombre")]
        public string Nombre { get; set; }

        [Required]
        [StringLength(150)]
        [Column("categoria")]
        public string Categoria { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; } = 0;

        [Column("stock_minimo")]
        public int StockMinimo { get; set; } = 5;

        [Column("id_proveedor")]
        public int IdProveedor { get; set; }

        [ForeignKey("IdProveedor")]
        [JsonIgnore]  // Esto oculta el objeto completo en Swagger
        public virtual Proveedor? Proveedor { get; set; }

        [StringLength(20)]
        [Column("estado")]
        public string Estado { get; set; } = "Activo";
    }
}
