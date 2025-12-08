using InnovaStock.API.Contexts;
using InnovaStock.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InnovaStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedorController : ControllerBase
    {
        private readonly InnovaStockDbContext _context;

        public ProveedorController(InnovaStockDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Proveedor>>> GetProveedores()
        {
            return await _context.Proveedores
                .Where(p => p.Estado == "Activo")
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Proveedor>> GetProveedor(int id)
        {
            var proveedor = await _context.Proveedores
                .FirstOrDefaultAsync(p => p.IdProveedor == id && p.Estado == "Activo");

            if (proveedor == null)
            {
                return NotFound("Proveedor no encontrado o está inactivo");
            }

            return proveedor;
        }

        [HttpPost]
        public async Task<ActionResult<Proveedor>> PostProveedor(Proveedor proveedor)
        {
            proveedor.IdProveedor = null;

            if (string.IsNullOrEmpty(proveedor.Estado))
            {
                proveedor.Estado = "Activo";
            }

            else
            {
                var estadoNormalizado = proveedor.Estado.Trim();
                if (!estadoNormalizado.Equals("Activo", StringComparison.OrdinalIgnoreCase) &&
                    !estadoNormalizado.Equals("Suspendido", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("El estado debe ser 'Activo' o 'Suspendido'");
                }
                proveedor.Estado = char.ToUpper(estadoNormalizado[0]) +
                                  estadoNormalizado.Substring(1).ToLower();
            }

            var proveedorDuplicado = await _context.Proveedores
                .Where(p => p.Estado == "Activo")
                .AnyAsync(p => p.Nombre.ToLower() == proveedor.Nombre.ToLower());

            if (proveedorDuplicado)
            {
                return BadRequest("Ya existe un proveedor activo con ese nombre");
            }


            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProveedor", new { id = proveedor.IdProveedor }, proveedor);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> PutProveedor(int id, Proveedor proveedor)
        {
            var proveedorExistente = await _context.Proveedores
                .FirstOrDefaultAsync(p => p.IdProveedor == id && p.Estado == "Activo");

            if (proveedorExistente == null)
            {
                return NotFound("Proveedor no encontrado");
            }

            var nombreDuplicado = await _context.Proveedores
                .Where(p => p.Estado == "Activo" && p.IdProveedor != id)
                .AnyAsync(p => p.Nombre.ToLower() == proveedor.Nombre.ToLower());

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro proveedor activo con ese nombre");
            }

            proveedorExistente.Nombre = proveedor.Nombre;
            proveedorExistente.Telefono = proveedor.Telefono;
            proveedorExistente.Correo = proveedor.Correo;

            if (!string.IsNullOrEmpty(proveedor.Estado))
            {
                var estadoNormalizado = proveedor.Estado.Trim();
                if (!estadoNormalizado.Equals("Activo", StringComparison.OrdinalIgnoreCase) &&
                    !estadoNormalizado.Equals("Suspendido", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("El estado debe ser 'Activo' o 'Suspendido'");
                }
                proveedorExistente.Estado = char.ToUpper(estadoNormalizado[0]) +
                                           estadoNormalizado.Substring(1).ToLower();
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProveedorExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return Ok(new
            {
                Mensaje = "Proveedor actualizado exitosamente",
                Proveedor = proveedorExistente
            });
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProveedor(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null)
            {
                return NotFound("Proveedor no encontrado");
            }

            if (proveedor.Estado == "Suspendido")
            {
                return BadRequest("El proveedor ya está inactivo");
            }

            proveedor.Estado = "Suspendido";
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mensaje = $"Proveedor '{proveedor.Nombre}' eliminado exitosamente",
                Id = proveedor.IdProveedor,
                Nombre = proveedor.Nombre,
                Estado = proveedor.Estado
            });
        }


        private bool ProveedorExists(int id)
        {
            return _context.Proveedores.Any(e => e.IdProveedor == id);
        }
    }
}