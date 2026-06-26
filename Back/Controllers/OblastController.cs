using Microsoft.AspNetCore.Mvc;
using Back.Models;
using Back.Services;

namespace Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OblastController : ControllerBase
    {
        private readonly OblastService _oblastService;

        public OblastController(OblastService oblastService)
        {
            _oblastService = oblastService;
        }

        [HttpGet("vratiSveOblasti")]
        public async Task<ActionResult<List<Oblast>>> VratiSveOblasti()
        {
            var oblasti = await _oblastService.VratiSveOblasti();
            return Ok(oblasti);
        }

        [HttpGet("vratiOblastPoId/{id}")]
        public async Task<ActionResult<Oblast>> VratiOblastPoId(int id)
        {
            var oblast = await _oblastService.VratiOblastPoId(id);

            if (oblast == null)
            {
                return NotFound($"Oblast sa ID {id} nije pronadjena.");
            }

            return Ok(oblast);
        }

        [HttpPost("dodajOblast")]
        public async Task<ActionResult<int>> DodajOblast([FromBody] Oblast oblast)
        {
            if (oblast == null)
            {
                return BadRequest("Podaci o oblasti su neispravni.");
            }

            var noviId = await _oblastService.DodajOblast(oblast);
            
            return CreatedAtAction(nameof(VratiOblastPoId), new { id = noviId }, noviId);
        }

        [HttpPut("updateOblast/{id}")]
        public async Task<IActionResult> UpdateOblast(int id, [FromBody] Oblast oblast)
        {
            if (id != oblast.Id)
            {
                return BadRequest("ID u URL-u se ne poklapa sa ID-jem u objektu.");
            }

            var updatedCount = await _oblastService.UpdateOblast(oblast);

            if (updatedCount == 0)
            {
                return NotFound($"Azuriranje nije uspelo. Oblast ID {id} ne postoji.");
            }

            return Ok(new { Message = "Oblast uspesno azurirana." });
        }

        [HttpDelete("obrisiOblast/{id}")]
        public async Task<IActionResult> ObrisiOblast(int id)
        {
            var deletedCount = await _oblastService.ObrisiOblast(id);

            if (deletedCount == 0)
            {
                return NotFound($"Brisanje nije uspelo. Oblast ID {id} ne postoji.");
            }

            return Ok(new { Message = "Oblast uspesno obrisana." });
        }
    }
}