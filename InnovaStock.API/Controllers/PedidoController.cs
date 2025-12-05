
using InnovaStock.API.Contexts;
using InnovaStock.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InnovaStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly InnovaStockDbContext _context;

        public PedidoController(InnovaStockDbContext context)
        {
            _context = context;
        }

        // GET: api/Pedido
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            return await _context.Pedidos
                .Include(p => p.Articulo)
                .Include(p => p.Empleado)
                .Where(p => p.Estado != "Cancelado")
                //.OrderByDescending(p => p.FechaPedido)
                .ToListAsync();
        }


        // GET: api/Pedido (ID)
        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Articulo)
                .Include(p => p.Empleado)
                .FirstOrDefaultAsync(p => p.IdPedido == id && p.Estado != "Cancelado");

            if (pedido == null)
            {
                return NotFound("Pedido no encontrado");
            }

            return pedido;
        }
        
        // POST: api/Pedido
        [HttpPost]
        public async Task<ActionResult<Pedido>> PostPedido(Pedido pedido)
        {
            // 1. Validar que el modelo sea válido
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 2. Validar cantidad positiva
            if (pedido.Cantidad <= 0)
            {
                return BadRequest("La cantidad debe ser mayor a 0");
            }

            // 3. Validar y normalizar estado
            if (string.IsNullOrEmpty(pedido.Estado))
            {
                pedido.Estado = "Pendiente";
            }
            else
            {
                // Validar que el estado sea uno de los permitidos por la BD
                var estadosValidos = new[] { "Pendiente", "En Proceso", "Completado", "Cancelado" };
                var estadoNormalizado = pedido.Estado.Trim();

                if (!estadosValidos.Any(e => e.Equals(estadoNormalizado, StringComparison.OrdinalIgnoreCase)))
                {
                    return BadRequest($"El estado debe ser uno de: {string.Join(", ", estadosValidos)}");
                }

                // Capitalizar como en la BD
                pedido.Estado = estadosValidos.First(e =>
                    e.Equals(estadoNormalizado, StringComparison.OrdinalIgnoreCase));
            }

            // 4. Validar que el artículo exista y esté activo
            var articuloValido = await _context.Articulos
                .AnyAsync(a => a.IdArticulo == pedido.IdArticulo && a.Estado == "Activo");

            if (!articuloValido)
            {
                var articuloExiste = await _context.Articulos
                    .AnyAsync(a => a.IdArticulo == pedido.IdArticulo);

                if (!articuloExiste)
                {
                    return BadRequest("El artículo no existe en la base de datos");
                }
                else
                {
                    return BadRequest("El artículo existe pero no está activo");
                }
            }

            // 5. Validar que el empleado exista y esté activo
            var empleadoValido = await _context.Empleados
                .AnyAsync(e => e.IdEmpleado == pedido.IdEmpleado && e.Estado == "Activo");

            if (!empleadoValido)
            {
                var empleadoExiste = await _context.Empleados
                    .AnyAsync(e => e.IdEmpleado == pedido.IdEmpleado);

                if (!empleadoExiste)
                {
                    return BadRequest("El empleado no existe en la base de datos");
                }
                else
                {
                    return BadRequest("El empleado existe pero no está activo");
                }
            }

            // 6. IMPORTANTE: Asegurar que el ID sea 0 para que la BD lo genere
            pedido.IdPedido = 0;

            // 7. Si no viene fecha, usar la actual
            if (pedido.FechaPedido == default)
            {
                pedido.FechaPedido = DateTime.Now;
            }

            // 8. Guardar en la base de datos
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            // 9. Cargar relaciones para la respuesta
            await _context.Entry(pedido)
                .Reference(p => p.Articulo)
                .LoadAsync();

            await _context.Entry(pedido)
                .Reference(p => p.Empleado)
                .LoadAsync();

            // 10. Retornar respuesta 201 Created
            return CreatedAtAction("GetPedido",
                new { id = pedido.IdPedido },
                pedido);
        }


        // DELETE: api/Pedido/5 (cambia estado a Cancelado)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePedido(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Articulo)
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null)
            {
                return NotFound("Pedido no encontrado");
            }

            if (pedido.Estado == "Cancelado")
            {
                return BadRequest("El pedido no existe");
            }

            pedido.Estado = "Cancelado";
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mensaje = $"Pedido #{pedido.IdPedido} cancelado exitosamente",
                Id = pedido.IdPedido,
                Estado = pedido.Estado,
                FechaCancelacion = DateTime.Now,
                ArticuloAfectado = pedido.Articulo?.Nombre,
                StockActual = pedido.Articulo?.Cantidad
            });
        }



    }
}