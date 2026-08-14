using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CEBD13_07_2026.Api.Data;

namespace CEBD13_07_2026.Api.Controllers
{
    [Route("api/localidades")]
    [ApiController]
    public class LocalidadesController : ControllerBase
    {
        private readonly ControlEscolarDbContext _context;

        public LocalidadesController(ControlEscolarDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLocalidades()
        {
            var localidades = await _context.Localidades
                .Select(l => new { IdLocalidad = l.IdLocalidad, Nombre = l.Nombre })
                .ToListAsync();

            return Ok(localidades);
        }
    }
}