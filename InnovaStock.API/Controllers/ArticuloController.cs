
using InnovaStock.API.Contexts;
using InnovaStock.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InnovaStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticuloController : ControllerBase
    {
        private readonly InnovaStockDbContext _context;

        public ArticuloController(InnovaStockDbContext context)
        {
            _context = context;
        }

        // GET: api/Articulo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Articulo>>> GetArticulos()
        {
            return await _context.Articulos
                .Include(a => a.Proveedor)
                .Where(a => a.Estado == "Activo") 
                .ToListAsync();
        }

        // GET: api/Articulo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Articulo>> GetArticulo(int id)
        {
            var articulo = await _context.Articulos
                .Include(a => a.Proveedor)
                .Where(a => a.Estado == "Activo")
                .FirstOrDefaultAsync(a => a.IdArticulo == id);

            if (articulo == null)
            {
                return NotFound();
            }

            return articulo;
        }

        [HttpPost]
        public async Task<ActionResult<Articulo>> PostArticulo(Articulo articulo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            if (articulo.Cantidad < 0)
            {
                return BadRequest("La cantidad no puede ser menor a 0");
            }

            if (articulo.StockMinimo < 5)
            {
                return BadRequest("El stock mínimo no puede ser menor a 5");
            }

            if (string.IsNullOrEmpty(articulo.Estado))
            {
                articulo.Estado = "Activo";
            }
            else
            {
                var estadoNormalizado = articulo.Estado.Trim();
                if (!estadoNormalizado.Equals("Activo", StringComparison.OrdinalIgnoreCase) &&
                    !estadoNormalizado.Equals("Inactivo", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("El estado debe ser 'Activo' o 'Inactivo'");
                }
                articulo.Estado = char.ToUpper(estadoNormalizado[0]) +
                                 estadoNormalizado.Substring(1).ToLower();
            }


            var proveedorValido = await _context.Proveedores
                .AnyAsync(p => p.IdProveedor == articulo.IdProveedor
                            && p.Estado == "Activo");

            if (!proveedorValido)
            {
                var proveedorExiste = await _context.Proveedores
                    .AnyAsync(p => p.IdProveedor == articulo.IdProveedor);

                if (!proveedorExiste)
                {
                    return BadRequest("El proveedor no existe en la base de datos");
                }
                else
                {
                    return BadRequest("El proveedor existe pero no está activo");
                }
            }

            var articuloDuplicado = await _context.Articulos
                .Where(a => a.Estado == "Activo")
                .AnyAsync(a => a.Nombre.ToLower() == articulo.Nombre.ToLower());

            if (articuloDuplicado)
            {
                return BadRequest("Ya existe un artículo con ese nombre");
            }

            articulo.IdArticulo = 0;

            _context.Articulos.Add(articulo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetArticulo",
                new { id = articulo.IdArticulo },
                articulo);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> PutArticulo(int id, Articulo articulo)
        {

            var articuloExistente = await _context.Articulos
                .FirstOrDefaultAsync(a => a.IdArticulo == id && a.Estado == "Activo");

            if (articuloExistente == null)
            {
                return NotFound("Artículo no encontrado o está inactivo");
            }

            if (articulo.Cantidad < 0)
            {
                return BadRequest("La cantidad no puede ser menor a 0");
            }


            if (articulo.StockMinimo < 5)
            {
                return BadRequest("El stock mínimo no puede ser menor a 5");
            }

            var proveedorActivo = await _context.Proveedores
                .AnyAsync(p => p.IdProveedor == articulo.IdProveedor
                            && p.Estado == "Activo");

            if (!proveedorActivo)
            {
                return BadRequest("El proveedor no existe");
            }

            if (!string.IsNullOrEmpty(articulo.Estado))
            {
                var estadoNormalizado = articulo.Estado.Trim();
                if (!estadoNormalizado.Equals("Activo", StringComparison.OrdinalIgnoreCase) &&
                    !estadoNormalizado.Equals("Inactivo", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("El estado debe ser 'Activo' o 'Inactivo'");
                }
                articuloExistente.Estado = char.ToUpper(estadoNormalizado[0]) +
                                          estadoNormalizado.Substring(1).ToLower();
            }

            var nombreDuplicado = await _context.Articulos
                .Where(a => a.Estado == "Activo" && a.IdArticulo != id) 
                .AnyAsync(a => a.Nombre.ToLower() == articulo.Nombre.ToLower());

            if (nombreDuplicado)
            {
                return BadRequest("Ya existe otro artículo activo con ese nombre");
            }

            articuloExistente.Nombre = articulo.Nombre;
            articuloExistente.Categoria = articulo.Categoria;
            articuloExistente.Cantidad = articulo.Cantidad;
            articuloExistente.StockMinimo = articulo.StockMinimo;
            articuloExistente.IdProveedor = articulo.IdProveedor;

            if (!string.IsNullOrEmpty(articulo.Estado))
            {
                var estadoNormalizado = articulo.Estado.Trim();
                if (estadoNormalizado.Equals("Activo", StringComparison.OrdinalIgnoreCase) ||
                    estadoNormalizado.Equals("Inactivo", StringComparison.OrdinalIgnoreCase))
                {
                    articuloExistente.Estado = char.ToUpper(estadoNormalizado[0]) +
                                              estadoNormalizado.Substring(1).ToLower();
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ArticuloExists(id))
                {
                    return NotFound();
                }
                throw;
            }
            return Ok(new
            {
                Mensaje = "Artículo actualizado exitosamente",
                Articulo = new
                {
                    Id = articuloExistente.IdArticulo,
                    articuloExistente.Nombre,
                    articuloExistente.Categoria,
                    articuloExistente.Cantidad,
                    articuloExistente.StockMinimo,
                    articuloExistente.IdProveedor,
                    articuloExistente.Estado
                }
            });
        }


        [HttpPatch("{id}/ajustar-cantidad")]
        public async Task<IActionResult> AjustarCantidad(int id, [FromQuery] int cantidad)

        {
            var articulo = await _context.Articulos
                .FirstOrDefaultAsync(a => a.IdArticulo == id && a.Estado == "Activo");

            if (articulo == null)
            {
                return NotFound("Artículo no encontrado o está cancelado");
            }

            if (articulo.Cantidad + cantidad < 0)
            {
                return BadRequest("No puede ser menor a 0");
            }

            articulo.Cantidad += cantidad;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mensaje = $"Cantidad actualizada: {articulo.Cantidad} unidades",
                ArticuloId = articulo.IdArticulo,
                NuevaCantidad = articulo.Cantidad
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArticulo(int id)
        {
            var articulo = await _context.Articulos.FindAsync(id);
            if (articulo == null)
            {
                return NotFound("Artículo no encontrado");
            }

            if (articulo.Estado == "Inactivo")
            {
                return BadRequest("El artículo ya está eliminado");
            }

            articulo.Estado = "Inactivo";
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mensaje = $"Artículo '{articulo.Nombre}' cancelado exitosamente",
                Id = articulo.IdArticulo,
                Nombre = articulo.Nombre,
                Estado = articulo.Estado
            });
        }

        private bool ArticuloExists(int id)
        {
            return _context.Articulos.Any(e => e.IdArticulo == id);
        }
    }

    
}