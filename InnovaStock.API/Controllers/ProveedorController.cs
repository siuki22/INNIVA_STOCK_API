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

        // GET: api/Proveedor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Proveedor>>> GetProveedores()
        {
            return await _context.Proveedores
                .Where(p => p.Estado == "Activo")
                .ToListAsync();
        }

        // GET: api/Proveedor/5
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

        // POST: api/Proveedor
        [HttpPost]
        public async Task<ActionResult<Proveedor>> PostProveedor(Proveedor proveedor)
        {
            // Si no viene estado, poner "Activo"
            if (string.IsNullOrEmpty(proveedor.Estado))
            {
                proveedor.Estado = "Activo";
            }

            // Si viene estado, validar que sea Activo/Inactivo
            else
            {
                var estadoNormalizado = proveedor.Estado.Trim();
                if (!estadoNormalizado.Equals("Activo", StringComparison.OrdinalIgnoreCase) &&
                    !estadoNormalizado.Equals("Inactivo", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("El estado debe ser 'Activo' o 'Inactivo'");
                }
                proveedor.Estado = char.ToUpper(estadoNormalizado[0]) +
                                  estadoNormalizado.Substring(1).ToLower();
            }

            // Validar que no exista proveedor activo con mismo nombre
            var proveedorDuplicado = await _context.Proveedores
                .Where(p => p.Estado == "Activo")
                .AnyAsync(p => p.Nombre.ToLower() == proveedor.Nombre.ToLower());

            if (proveedorDuplicado)
            {
                return BadRequest("Ya existe un proveedor activo con ese nombre");
            }

            // Asegurar ID = 0
            proveedor.IdProveedor = 0;

            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProveedor", new { id = proveedor.IdProveedor }, proveedor);
        }


        // PUT: api/Proveedor/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProveedor(int id, Proveedor proveedor)
        {
            //Buscar proveedor activo
            var proveedorExistente = await _context.Proveedores
                .FirstOrDefaultAsync(p => p.IdProveedor == id && p.Estado == "Activo");

            if (proveedorExistente == null)
            {
                return NotFound("Proveedor no encontrado");
            }

            // Validar nombre único (excluyendo este)
            var nombreDuplicado = await _context.Proveedores
                .Where(p => p.Estado == "Activo" && p.IdProveedor != id)
                .AnyAsync(p => p.Nombre.ToLower() == proveedor.Nombre.ToLower());

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro proveedor activo con ese nombre");
            }

            // Actualizar campos (ignorar IdProveedor del JSON)
            proveedorExistente.Nombre = proveedor.Nombre;
            proveedorExistente.Telefono = proveedor.Telefono;
            proveedorExistente.Correo = proveedor.Correo;

            // Validar estado si viene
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


        // DELETE: api/Proveedor/5 (eliminación lógica)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProveedor(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null)
            {
                return NotFound("Proveedor no encontrado");
            }

            // Verificar si ya está inactivo
            if (proveedor.Estado == "Suspendido")
            {
                return BadRequest("El proveedor ya está inactivo");
            }

            // Cambiar estado a Inactivo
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