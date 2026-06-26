using Microsoft.AspNetCore.Mvc;
using Back.Services;
using Back.Models;

namespace Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaterijalController : ControllerBase
    {
        private readonly MaterijalService _materijalService;
        public MaterijalController(MaterijalService materijalProvider)
        {
            _materijalService = materijalProvider;
        }

        [HttpGet("vratiSveMaterijale")]
        public async Task<IActionResult> VratiSveMaterijale()
        {
            try
            {
                var materijali = await _materijalService.VratiSveMaterijale();
                return Ok(materijali);
            }
            catch(Exception ex)
            {
                return BadRequest($"Greska pri citanju svih materijala: {ex.Message}");
            }
        }

        [HttpGet("vratiMaterijalPoId/{id}")]
        public async Task<IActionResult> VratiMaterijalPoId(int id)
        {
            try
            {
                var materijal = await _materijalService.VratiMaterijalPoId(id);
                if (materijal == null)
                    return NotFound($"Materijal ID: {id} ne postoji.");

                return Ok(materijal);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greska pri citanju materijala: {ex.Message}");
            }
        }

        [HttpGet("vratiMaterijalePoTipu/{tip}")]
        public async Task<IActionResult> VratiMaterijalePoTipu(string tip)
        {
            try
            {
                var materijali = await _materijalService.VratiMaterijalePoTipu(tip);

                if (materijali == null || !materijali.Any())
                    return NotFound($"Ne postoje materijali izabranog tipa.");

                return Ok(materijali);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja materijala: {ex.Message}");
            }
        }

        [HttpGet("vratiMaterijalePoGodini/{godina}")]
        public async Task<IActionResult> VratiMaterijalePoGodini(int godina)
        {
            try
            {
                var materijali = await _materijalService.VratiMaterijalePoGodini(godina);

                if (materijali == null || !materijali.Any())
                    return NotFound($"Ne postoje materijali iz izabrane godine.");

                return Ok(materijali);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja materijala: {ex.Message}");
            }
        }

        [HttpGet("vratiMaterijalePoTezini/{difficulty}")]
        public async Task<IActionResult> VratiMaterijalePoTezini(double difficulty)
        {
            try
            {
                var materijali = await _materijalService.VratiMaterijalePoTezini(difficulty);

                if (materijali == null || !materijali.Any())
                    return NotFound($"Ne postoje materijali izabrane tezine.");

                return Ok(materijali);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja materijala: {ex.Message}");
            }
        }

        [HttpGet("vratiMaterijalePoBrojuStrana/{brojStrana}")]
        public async Task<IActionResult> VratiMaterijalePoBrojuStrana(int brojStrana)
        {
            try
            {
                var materijali = await _materijalService.VratiMaterijalePoBrojuStrana(brojStrana);

                if (materijali == null || !materijali.Any())
                    return NotFound($"Ne postoje materijali sa izabranim ili manjim brojem strana.");

                return Ok(materijali);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja materijala: {ex.Message}");
            }
        }

        [HttpGet("vratiMaterijalePoTrajanju/{trajanje}")]
        public async Task<IActionResult> VratiMaterijalePoTrajanju(int trajanje)
        {
            try
            {
                var materijali = await _materijalService.VratiMaterijalePoTrajanju(trajanje);

                if (materijali == null || !materijali.Any())
                    return NotFound($"Ne postoje materijali izabranog ili kraceg trajanja.");

                return Ok(materijali);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja materijala: {ex.Message}");
            }
        }

        [HttpPost("dodajMaterijal")]
        public async Task<IActionResult> DodajMaterijal([FromBody] Materijal materijal)
        {
            if (materijal == null) return BadRequest("Materijal nije prosledjen.");
            if (string.IsNullOrWhiteSpace(materijal.Ime)) return BadRequest("Ime je obavezno.");

            var newId = await _materijalService.DodajMaterijal(materijal);

            materijal.Id = newId;
            return Ok(new { message = "Materijal dodat.", id = newId, materijal });
        }

        [HttpPut("updateMaterijala/{id}")]
        public async Task<IActionResult> UpdateMaterijala(int id, [FromBody] Materijal materijal)
        {
            try
            {
                if (materijal == null)
                    return BadRequest("Materijal nije prosledjen.");

                if (materijal.Id != 0 && materijal.Id != id)
                    return BadRequest("ID u ruti i u telu zahteva se ne poklapaju.");

                materijal.Id = id;

                // proveri da li postoji
                var existing = await _materijalService.VratiMaterijalPoId(id);
                if (existing == null)
                    return NotFound($"Materijal ID {id} ne postoji.");

                await _materijalService.UpdateMaterijala(materijal);
                return Ok("Materijal uspesno azuriran.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Greska pri azuriranju materijala: {ex.Message}");
            }
        }

        [HttpDelete("obrisiMaterijal/{id}")]
        public async Task<IActionResult> ObrisiMaterijal(int id)
        {
            try
            {
                var existing = await _materijalService.VratiMaterijalPoId(id);
                if (existing == null)
                    return NotFound($"Materijal ID {id} ne postoji.");

                await _materijalService.ObrisiMaterijal(id);
                return Ok("Materijal uspešno obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Greska pri brisanju materijala: {ex.Message}");
            }
        }
    }




}