
using InnovaStock.API.Contexts;
using InnovaStock.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InnovaStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly InnovaStockDbContext _context;

        public EmpleadoController(InnovaStockDbContext context)
        {
            _context = context;
        }

        // GET: api/Empleado
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetEmpleados()
        {
            return await _context.Empleados
                .Where(e => e.Estado == "Activo") // ← Solo empleados activos
                .Select(e => new Empleado
                {
                    IdEmpleado = e.IdEmpleado,
                    Nombre = e.Nombre,
                    Usuario = e.Usuario,
                    Cargo = e.Cargo,
                    Estado = e.Estado,
                    Contrasena = null // ← No mostrar contraseñas
                })
                .ToListAsync();
        }

        // GET: api/Empleado/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Empleado>> GetEmpleado(int id)
        {
            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.IdEmpleado == id && e.Estado == "Activo");

            if (empleado == null)
            {
                return NotFound("Empleado no encontrado o está inactivo");
            }

            empleado.Contrasena = null; // No mostrar contraseña
            return empleado;
        }

        // POST: api/Empleado
        [HttpPost]
        public async Task<ActionResult<Empleado>> PostEmpleado(Empleado empleado)
        {
            // 1. Validar que el modelo sea válido
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 2. Validar y normalizar estado
            if (string.IsNullOrEmpty(empleado.Estado))
            {
                empleado.Estado = "Activo";
            }
            else
            {
                var estadoNormalizado = empleado.Estado.Trim();
                if (!estadoNormalizado.Equals("Activo", StringComparison.OrdinalIgnoreCase) &&
                    !estadoNormalizado.Equals("Suspendido", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("El estado debe ser 'Activo' o 'Suspendido'");
                }
                empleado.Estado = char.ToUpper(estadoNormalizado[0]) +
                                 estadoNormalizado.Substring(1).ToLower();
            }

            // 3. Validar que el usuario no exista (entre activos)
            var usuarioExistente = await _context.Empleados
                .Where(e => e.Estado == "Activo")
                .AnyAsync(e => e.Usuario.ToLower() == empleado.Usuario.ToLower());

            if (usuarioExistente)
            {
                return BadRequest("Ya existe un empleado activo con ese nombre de usuario");
            }

            // 4. Validar longitud mínima de contraseña (ejemplo: 6 caracteres)
            if (string.IsNullOrEmpty(empleado.Contrasena) || empleado.Contrasena.Length < 6)
            {
                return BadRequest("La contraseña debe tener al menos 6 caracteres");
            }

            // 5. Validar campos requeridos
            if (string.IsNullOrEmpty(empleado.Nombre))
            {
                return BadRequest("El nombre es requerido");
            }

            if (string.IsNullOrEmpty(empleado.Cargo))
            {
                return BadRequest("El cargo es requerido");
            }

            // 6. Asegurar que el ID sea 0 para que la BD lo genere
            empleado.IdEmpleado = 0;

            // 7. Guardar en la base de datos
            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            // 8. Retornar respuesta sin contraseña
            empleado.Contrasena = null;
            return CreatedAtAction("GetEmpleado",
                new { id = empleado.IdEmpleado },
                empleado);
        }


        
        // PUT: api/Empleado/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmpleado(int id, Empleado empleado)
        {
            // 1. Validar que el modelo sea válido
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // 2. Buscar empleado activo con el ID de la URL
            var empleadoExistente = await _context.Empleados
                .FirstOrDefaultAsync(e => e.IdEmpleado == id && e.Estado == "Activo");

            if (empleadoExistente == null)
            {
                return NotFound("Empleado no encontrado o está inactivo");
            }

            // 3. Validar usuario único (excluyendo el actual)
            var usuarioDuplicado = await _context.Empleados
                .Where(e => e.Estado == "Activo" && e.IdEmpleado != id)
                .AnyAsync(e => e.Usuario.ToLower() == empleado.Usuario.ToLower());

            if (usuarioDuplicado)
            {
                return BadRequest("Ya existe otro empleado activo con ese nombre de usuario");
            }

            // 4. Validar estado (si se envía)
            if (!string.IsNullOrEmpty(empleado.Estado))
            {
                var estadoNormalizado = empleado.Estado.Trim();
                if (!estadoNormalizado.Equals("Activo", StringComparison.OrdinalIgnoreCase) &&
                    !estadoNormalizado.Equals("Inactivo", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("El estado debe ser 'Activo' o 'Inactivo'");
                }
                empleadoExistente.Estado = char.ToUpper(estadoNormalizado[0]) +
                                          estadoNormalizado.Substring(1).ToLower();
            }

            // 5. Validar longitud mínima de contraseña si se está actualizando
            if (!string.IsNullOrEmpty(empleado.Contrasena))
            {
                if (empleado.Contrasena.Length < 6)
                {
                    return BadRequest("La contraseña debe tener al menos 6 caracteres");
                }
                empleadoExistente.Contrasena = empleado.Contrasena;
            }

            // 6. Actualizar campos
            empleadoExistente.Nombre = empleado.Nombre;
            empleadoExistente.Usuario = empleado.Usuario;
            empleadoExistente.Cargo = empleado.Cargo;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpleadoExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            // 7. Devolver respuesta con datos actualizados (sin contraseña)
            return Ok(new
            {
                Mensaje = "Empleado actualizado exitosamente",
                Empleado = new
                {
                    Id = empleadoExistente.IdEmpleado,
                    empleadoExistente.Nombre,
                    empleadoExistente.Usuario,
                    empleadoExistente.Cargo,
                    empleadoExistente.Estado,
                    Contrasena = (string)null
                }
            });
        }

        // DELETE: api/Empleado/5 (eliminación lógica)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpleado(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
            {
                return NotFound("Empleado no encontrado");
            }

            // Verificar si ya está inactivo
            if (empleado.Estado == "Suspendido")
            {
                return BadRequest("El empleado ya está eliminado");
            }

            // ELIMINACIÓN LÓGICA: Cambiar estado a Inactivo
            empleado.Estado = "Suspendido";
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mensaje = $"Empleado '{empleado.Nombre}' eliminado exitosamente",
                Id = empleado.IdEmpleado,
                Nombre = empleado.Nombre,
                Estado = empleado.Estado
            });
        }

        // POST: api/Empleado/login
        [HttpPost("login")]
        public async Task<ActionResult<Empleado>> Login(CredencialesLiderDepartamento credenciales)
        {
            if (credenciales == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.Usuario == credenciales.Usuario && e.Estado == "Activo");

            if (empleado == null)
            {
                return Unauthorized("Usuario no encontrado o inactivo");
            }

            // COMPARACIÓN EN TEXTO PLANO (temporal)
            if (empleado.Contrasena != credenciales.Contrasena)
            {
                return Unauthorized("Contraseña incorrecta");
            }

            // Crear respuesta sin contraseña
            var respuesta = new
            {
                empleado.IdEmpleado,
                empleado.Nombre,
                empleado.Usuario,
                empleado.Cargo,
                empleado.Estado,
                Mensaje = $"Bienvenido {empleado.Nombre} ({empleado.Cargo})"
            };

            return Ok(respuesta);
        }

        // PATCH: api/Empleado/5/cambiar-contrasena
        [HttpPatch("{id}/cambiar-contrasena")]
        public async Task<IActionResult> CambiarContrasena(int id, [FromBody] CambioContrasenaDto cambioContrasena)
        {
            // Buscar empleado activo
            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.IdEmpleado == id && e.Estado == "Activo");

            if (empleado == null)
            {
                return NotFound("Empleado no encontrado o está inactivo");
            }

            // Validar contraseña actual
            if (empleado.Contrasena != cambioContrasena.ContrasenaActual)
            {
                return BadRequest("La contraseña actual es incorrecta");
            }

            // Validar nueva contraseña
            if (string.IsNullOrEmpty(cambioContrasena.NuevaContrasena) ||
                cambioContrasena.NuevaContrasena.Length < 6)
            {
                return BadRequest("La nueva contraseña debe tener al menos 6 caracteres");
            }

            // Actualizar contraseña
            empleado.Contrasena = cambioContrasena.NuevaContrasena;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mensaje = "Contraseña actualizada exitosamente",
                EmpleadoId = empleado.IdEmpleado
            });
        }

        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.IdEmpleado == id);
        }
    }

    public class CambioContrasenaDto
    {
        public string ContrasenaActual { get; set; }
        public string NuevaContrasena { get; set; }
    }
}
