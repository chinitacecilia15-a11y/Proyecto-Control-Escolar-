using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CEBD13_07_2026.Api.Data;

namespace CEBD13_07_2026.Api.Controllers
{
    [Route("api/estados")]
    [ApiController]
    public class EstadosController : ControllerBase
    {
        private readonly ControlEscolarDbContext _context;

        public EstadosController(ControlEscolarDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetEstados()
        {
            // Usamos directamente el DbSet configurado en tu DbContext
            var estados = await _context.Estados
                .Select(e => new { IdEstado = e.IdEstado, Nombre = e.Nombre })
                .ToListAsync();

            return Ok(estados);
        }
    }
}