
using InnovaStock.API.Contexts;
using InnovaStock.API.Models;
using InnovaStock.API.Service;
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetEmpleados()
        {
            return await _context.Empleados
                .Where(e => e.Estado == "Activo") 
                .Select(e => new Empleado
                {
                    IdEmpleado = e.IdEmpleado,
                    Nombre = e.Nombre,
                    Usuario = e.Usuario,
                    Cargo = e.Cargo,
                    Estado = e.Estado,
                    Contrasena = null 
                })
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Empleado>> GetEmpleado(int id)
        {
            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.IdEmpleado == id && e.Estado == "Activo");

            if (empleado == null)
            {
                return NotFound("Empleado no encontrado o está inactivo");
            }

            empleado.Contrasena = null; 
            return empleado;
        }

        [HttpPost]
        public async Task<ActionResult<Empleado>> PostEmpleado(Empleado empleado)
        {
            var hasher = new PasswordHasher();
            empleado.Contrasena = hasher.HashPassword(empleado.Contrasena);


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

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

            var usuarioExistente = await _context.Empleados
                .Where(e => e.Estado == "Activo")
                .AnyAsync(e => e.Usuario.ToLower() == empleado.Usuario.ToLower());

            if (usuarioExistente)
            {
                return BadRequest("Ya existe un empleado activo con ese nombre de usuario");
            }

            if (string.IsNullOrEmpty(empleado.Contrasena) || empleado.Contrasena.Length < 6)
            {
                return BadRequest("La contraseña debe tener al menos 6 caracteres");
            }

            if (string.IsNullOrEmpty(empleado.Nombre))
            {
                return BadRequest("El nombre es requerido");
            }

            if (string.IsNullOrEmpty(empleado.Cargo))
            {
                return BadRequest("El cargo es requerido");
            }

            empleado.IdEmpleado = 0;

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            empleado.Contrasena = null;
            return CreatedAtAction("GetEmpleado",
                new { id = empleado.IdEmpleado },
                empleado);
        }


        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmpleado(int id, Empleado empleado)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var empleadoExistente = await _context.Empleados
                .FirstOrDefaultAsync(e => e.IdEmpleado == id && e.Estado == "Activo");

            if (empleadoExistente == null)
            {
                return NotFound("Empleado no encontrado o está inactivo");
            }

            var usuarioDuplicado = await _context.Empleados
                .Where(e => e.Estado == "Activo" && e.IdEmpleado != id)
                .AnyAsync(e => e.Usuario.ToLower() == empleado.Usuario.ToLower());

            if (usuarioDuplicado)
            {
                return BadRequest("Ya existe otro empleado activo con ese nombre de usuario");
            }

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

            if (!string.IsNullOrEmpty(empleado.Contrasena))
            {
                if (empleado.Contrasena.Length < 6)
                {
                    return BadRequest("La contraseña debe tener al menos 6 caracteres");
                }
                if (!string.IsNullOrEmpty(empleado.Contrasena))
                {
                    if (empleado.Contrasena.Length < 6)
                        return BadRequest("La contraseña debe tener al menos 6 caracteres");

                    var hasher = new PasswordHasher();
                    empleadoExistente.Contrasena = hasher.HashPassword(empleado.Contrasena);
                }

            }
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpleado(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
            {
                return NotFound("Empleado no encontrado");
            }

            if (empleado.Estado == "Suspendido")
            {
                return BadRequest("El empleado ya está eliminado");
            }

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

            var hasher = new PasswordHasher();

            if (!hasher.Verificar(credenciales.Contrasena, empleado.Contrasena))
            {
                return Unauthorized("Contraseña incorrecta");
            }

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
        
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchEmpleado(int id, [FromBody] Dictionary<string, object> cambios)
        {
            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.IdEmpleado == id && e.Estado == "Activo");

            if (empleado == null)
                return NotFound("Empleado no encontrado o está inactivo");

            foreach (var item in cambios)
            {
                switch (item.Key.ToLower())
                {
                    case "nombre":
                        empleado.Nombre = item.Value.ToString();
                        break;

                    case "usuario":
                        empleado.Usuario = item.Value.ToString();
                        break;

                    case "cargo":
                        empleado.Cargo = item.Value.ToString();
                        break;

                    case "estado":
                        empleado.Estado = item.Value.ToString();
                        break;

                    case "contrasena":
                        var nueva = item.Value.ToString();

                        if (nueva.Length < 6)
                            return BadRequest("La contraseña debe tener al menos 6 caracteres");

                        var hasher = new PasswordHasher();
                        empleado.Contrasena = hasher.HashPassword(nueva);

                        break;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mensaje = "Empleado actualizado",
                empleado.IdEmpleado,
                empleado.Nombre,
                empleado.Usuario
            });
        }


        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.IdEmpleado == id);
        }
    }

}
