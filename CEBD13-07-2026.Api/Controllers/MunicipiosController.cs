using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CEBD13_07_2026.Api.Data;

namespace CEBD13_07_2026.Api.Controllers
{
    [Route("api/municipios")]
    [ApiController]
    public class MunicipiosController : ControllerBase
    {
        private readonly ControlEscolarDbContext _context;

        public MunicipiosController(ControlEscolarDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetMunicipios()
        {
            var municipios = await _context.Municipios
                .Select(m => new { IdMunicipio = m.IdMunicipio, Nombre = m.Nombre })
                .ToListAsync();

            return Ok(municipios);
        }
    }
}