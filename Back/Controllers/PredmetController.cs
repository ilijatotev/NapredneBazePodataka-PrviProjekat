using Microsoft.AspNetCore.Mvc;
using Back.Models;
using Back.Services;

namespace Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredmetController : ControllerBase
    {
        private readonly PredmetService _predmetService;

        public PredmetController(PredmetService predmetService)
        {
            _predmetService = predmetService;
        }

        [HttpGet("vratiSvePredmete")]
        public async Task<ActionResult<List<Predmet>>> VratiSvePredmete()
        {
            var predmeti = await _predmetService.VratiSvePredmete();
            return Ok(predmeti);
        }

        [HttpGet("VratiPredmetPoId/{id}")]
        public async Task<ActionResult<Predmet>> VratiPredmetPoId(int id)
        {
            var predmet = await _predmetService.VratiPredmetPoId(id);

            if (predmet == null)
            {
                return NotFound($"Predmet sa ID {id} nije pronadjen.");
            }

            return Ok(predmet);
        }

        [HttpGet("vratiPredmetePoSemestru/{semestar}")]
        public async Task<IActionResult> VratiPredmetePoSemestru(int semestar)
        {
            try
            {
                var predmeti = await _predmetService.VratiPredmetePoSemestru(semestar);

                if (predmeti == null || !predmeti.Any())
                    return NotFound($"Ne postoje predmeti iz {semestar}. semestra.");

                return Ok(predmeti);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja predmeta: {ex.Message}");
            }
        }

        [HttpGet("vratiPredmetePoGodini/{godina}")]
        public async Task<IActionResult> VratiPredmetePoGodini(int godina)
        {
            try
            {
                var predmeti = await _predmetService.VratiPredmetePoSemestru(godina);

                if (predmeti == null || !predmeti.Any())
                    return NotFound($"Ne postoje predmeti iz {godina}. godine.");

                return Ok(predmeti);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja predmeta: {ex.Message}");
            }
        }

        [HttpPost("dodajPredmet")]
        public async Task<ActionResult<int>> DodajPredmet([FromBody] Predmet predmet)
        {
            if (predmet == null)
            {
                return BadRequest("Podaci o predmetu su neispravni.");
            }

            var noviId = await _predmetService.DodajPredmet(predmet);
            return CreatedAtAction(nameof(VratiPredmetPoId), new { id = noviId }, noviId);
        }

        [HttpPut("updatePredmet/{id}")]
        public async Task<IActionResult> UpdatePredmet(int id, [FromBody] Predmet predmet)
        {
            if (id != predmet.Id)
            {
                return BadRequest("ID u URL-u i ID u telu zahteva se ne poklapaju.");
            }

            var updatedCount = await _predmetService.UpdatePredmet(predmet);

            if (updatedCount == 0)
            {
                return NotFound($"Azuriranje nije uspelo. Predmet sa ID {id} ne postoji.");
            }

            return Ok(new { Message = "Predmet azuriran." });
        }

        [HttpDelete("obrisiPredmet/{id}")]
        public async Task<IActionResult> ObrisiPredmet(int id)
        {
            var deletedCount = await _predmetService.ObrisiPredmet(id);

            if (deletedCount == 0)
            {
                return NotFound($"Brisanje nije uspelo. Predmet sa ID {id} nije pronadjen.");
            }

            return Ok(new { Message = "Predmet obrisan." });
        }

        [HttpGet("detalji/{id}")]
        public async Task<IActionResult> VratiDetalje(int id)
        {
            var detalji = await _predmetService.VratiDetaljePredmeta(id);
            if (detalji == null) return NotFound("Predmet nije pronađen.");
            return Ok(detalji);
        }

        [HttpGet("{id}/predispitne")]
        public async Task<IActionResult> GetPredispitne(int id)
        {
            var obaveze = await _predmetService.VratiPredispitneObaveze(id);
            if (obaveze==null) return NotFound("obaveze nisu pronadjene");    
            return Ok(obaveze);
        }

    }
}