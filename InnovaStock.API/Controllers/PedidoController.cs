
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            return await _context.Pedidos
                .Include(p => p.Articulo)
                .Include(p => p.Empleado)
                .Where(p => p.Estado != "Cancelado")
                .ToListAsync();
        }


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
        
        [HttpPost]
        public async Task<ActionResult<Pedido>> PostPedido(Pedido pedido)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (pedido.Cantidad <= 0)
            {
                return BadRequest("La cantidad debe ser mayor a 0");
            }

            if (string.IsNullOrEmpty(pedido.Estado))
            {
                pedido.Estado = "Pendiente";
            }
            else
            {
                var estadosValidos = new[] { "Pendiente", "En Proceso", "Completado", "Cancelado" };
                var estadoNormalizado = pedido.Estado.Trim();

                if (!estadosValidos.Any(e => e.Equals(estadoNormalizado, StringComparison.OrdinalIgnoreCase)))
                {
                    return BadRequest($"El estado debe ser uno de: {string.Join(", ", estadosValidos)}");
                }

                pedido.Estado = estadosValidos.First(e =>
                    e.Equals(estadoNormalizado, StringComparison.OrdinalIgnoreCase));
            }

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

            pedido.IdPedido = 0;

            if (pedido.FechaPedido == default)
            {
                pedido.FechaPedido = DateTime.Now;
            }

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            await _context.Entry(pedido)
                .Reference(p => p.Articulo)
                .LoadAsync();

            await _context.Entry(pedido)
                .Reference(p => p.Empleado)
                .LoadAsync();

            return CreatedAtAction("GetPedido",
                new { id = pedido.IdPedido },
                pedido);
        }

        [HttpPatch("{id}/estado/{nuevoEstado}")]
        public async Task<IActionResult> CambiarEstadoPorPath(int id, string nuevoEstado)
        {
            var estadosValidos = new[] { "Pendiente", "En Proceso", "Completado", "Cancelado" };
            var estadoNormalizado = nuevoEstado.Trim();

            if (!estadosValidos.Any(e =>
                e.Equals(estadoNormalizado, StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest($"Estado inválido. Debe ser uno de: {string.Join(", ", estadosValidos)}");
            }

            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null)
            {
                return NotFound("Pedido no encontrado");
            }

            pedido.Estado = estadosValidos.First(e =>
                e.Equals(estadoNormalizado, StringComparison.OrdinalIgnoreCase));

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mensaje = $"Estado del pedido #{pedido.IdPedido} actualizado",
                NuevoEstado = pedido.Estado
            });
        }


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