using InnovaStock.API.Models;
using Microsoft.EntityFrameworkCore;

namespace InnovaStock.API.Contexts
{
    public class InnovaStockDbContext : DbContext
    {
        public InnovaStockDbContext(DbContextOptions<InnovaStockDbContext> options) : base(options) { }

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Alerta> Alertas { get; set; }
    }
}

