
using InnovaStock.API.Contexts;
using InnovaStock.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InnovaStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlertaController : ControllerBase
    {
        private readonly InnovaStockDbContext _context;

        public AlertaController(InnovaStockDbContext context)
        {
            _context = context;
        }

        // GET: api/Alerta
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Alerta>>> GetAlertas()
        {
            return await _context.Alertas
                .Include(a => a.Articulo)
                .OrderByDescending(a => a.Fecha)
                .Take(50) // Limitar a las últimas 50 alertas
                .ToListAsync();
        }


        // GET: api/Alerta/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Alerta>> GetAlerta(int id)
        {
            var alerta = await _context.Alertas
                .Include(a => a.Articulo)
                .FirstOrDefaultAsync(a => a.IdAlerta == id);

            if (alerta == null)
            {
                return NotFound("Alerta no encontrada");
            }

            return alerta;
        }

        // DELETE: api/Alerta/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlerta(int id)
        {
            var alerta = await _context.Alertas.FindAsync(id);
            if (alerta == null)
            {
                return NotFound();
            }

            _context.Alertas.Remove(alerta);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}