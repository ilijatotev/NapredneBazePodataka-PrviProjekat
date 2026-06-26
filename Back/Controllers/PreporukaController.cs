using Microsoft.AspNetCore.Mvc;
using Back.Models;
using Back.Services;
using Back.DTOs;

namespace Back.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class PreporukaController : ControllerBase
    {
        private readonly PreporukaService _preporukaService;
        public PreporukaController(PreporukaService preporukaService) => _preporukaService = preporukaService;

        [HttpGet("{studentId}/interesovanje")]
        public async Task<IActionResult> GetPoInteresovanju(int studentId, [FromQuery] int semestar)
        {
            var rezultati = await _preporukaService.PreporukaPoInteresovanju(studentId, semestar);
            return Ok(rezultati);
        }

        [HttpGet("{studentId}/prolaznost")]
        public async Task<IActionResult> GetPoProlaznosti(int studentId, [FromQuery] int semestar)
        {
            var rezultati = await _preporukaService.PreporukaPoProlaznosti(studentId, semestar);
            return Ok(rezultati);
        }

        [HttpGet("{studentId}/ocena")]
        public async Task<IActionResult> GetPoOceni(int studentId, [FromQuery] int semestar)
        {
            var rezultati = await _preporukaService.PreporukaPoProsecnojOceni(studentId, semestar);
            return Ok(rezultati);
        }

        [HttpGet("{studentId}/predispitne")]
        public async Task<IActionResult> GetPoPredispitnim(int studentId, [FromQuery] int semestar)
        {
            var rezultati = await _preporukaService.PreporukaPoPredispitnim(studentId, semestar);
            return Ok(rezultati);
        }

        [HttpGet("{studentId}/materijali")]
        public async Task<IActionResult> GetPoMaterijalima(int studentId, [FromQuery] int semestar)
        {
            var rezultati = await _preporukaService.PreporukaPoMaterijalima(studentId, semestar);
            return Ok(rezultati);
        }

        [HttpGet("predmet/{predmetId}/preporuka-materijala/oblasti")]
        public async Task<IActionResult> GetMaterijaliPoOblastima(int predmetId)
        {
            var rezultati = await _preporukaService.PreporuciMaterijalPoPokrivenosti(predmetId);
            
            if (rezultati.Count == 0)
                return NotFound("Nema materijala koji pokrivaju oblasti ovog predmeta.");

            return Ok(rezultati);
        }

        [HttpGet("predmet/{predmetId}/preporuka-materijala/godina")]
        public async Task<IActionResult> GetPoGodini(int predmetId)
        {
            var rezultati = await _preporukaService.PreporuciMaterijalePoGodini(predmetId);
            return Ok(rezultati);
        }

        [HttpGet("predmet/{predmetId}/preporuka-materijala/vaznost")]
        public async Task<IActionResult> GetPoVaznosti(int predmetId)
        {
            var rezultati = await _preporukaService.PreporuciMaterijalePoVaznosti(predmetId);
            return Ok(rezultati);
        }

    }
/*
        [HttpGet("predmeti-filteri")]
        public async Task<IActionResult> GetSviPredmeti(
            [FromQuery] int studentId, 
            [FromQuery] int? espb = null, 
            [FromQuery] int? semestar = null, 
            [FromQuery] int? godina = null, 
            [FromQuery] string? tip = null)
        {
            if (studentId <= 0)
            {
                return BadRequest("ID studenta je obavezan");
            }
            try
            {
                var rezultati = await _service.GetSviPredmeti(espb, semestar, godina, tip);
                return Ok(rezultati);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Greska u beku: {ex.Message}");
            }
        }


        [HttpGet("preporuka-interesovanje")]
        public async Task<IActionResult> GetPreporukaPoOcenama(
            [FromQuery] int studentId, 
            [FromQuery] int? espb = null, 
            [FromQuery] int? semestar = null, 
            [FromQuery] int? godina = null, 
            [FromQuery] string? tip = null)
        {
            if (studentId <= 0)
            {
                return BadRequest("ID studenta je obavezan");
            }
            try
            {
                var rezultati = await _service.PreporukaPredmetaPoOcenamaOblasti(studentId, espb, semestar, godina, tip);
                return Ok(rezultati);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Greska u beku: {ex.Message}");
            }
        }

        [HttpGet("preporuka-studyhours")]
        public async Task<IActionResult> GetPreporukaPoStudyHours(
            [FromQuery] int studentId, 
            [FromQuery] int? espb = null, 
            [FromQuery] int? semestar = null, 
            [FromQuery] int? godina = null, 
            [FromQuery] string? tip = null)
        {
            if (studentId <= 0)
            {
                return BadRequest("ID studenta je obavezan");
            }
            try
            {
                var rezultati = await _service.PreporukaPredmetaPoStudyHours(studentId, espb, semestar, godina, tip);
                return Ok(rezultati);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Greska u beku: {ex.Message}");
            }
        }

        [HttpGet("preporuka-prosecna-ocena")]
        public async Task<IActionResult> GetPreporukaPoProsOceni(
            [FromQuery] int studentId, 
            [FromQuery] int? espb = null, 
            [FromQuery] int? semestar = null, 
            [FromQuery] int? godina = null, 
            [FromQuery] string? tip = null)
        {
            if (studentId <= 0)
            {
                return BadRequest("ID studenta je obavezan");
            }
            try
            {
                var rezultati = await _service.PreporukaPredmetaPoProsOceni(studentId, espb, semestar, godina, tip);
                return Ok(rezultati);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Greska u beku: {ex.Message}");
            }
        }

        [HttpGet("preporuka-prolaznost")]
        public async Task<IActionResult> GetPreporukaPoProlaznosti(
            [FromQuery] string? ispitniRok = null,
            [FromQuery] double? pragProlaznosti = null, 
            [FromQuery] int? espb = null, 
            [FromQuery] int? semestar = null, 
            [FromQuery] int? godina = null, 
            [FromQuery] string? tip = null)
        {
            try
            {
                var rezultati = await _service.PreporukaPredmetaPoProlaznosti(ispitniRok, pragProlaznosti, espb, semestar, godina, tip);
                return Ok(rezultati);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Greska u beku: {ex.Message}");
            }
        }

        [HttpGet("preporuka-materijali")]
        public async Task<IActionResult> GetPreporukaPoMaterijalima(
            [FromQuery] int? godinaMaterijala = null, 
            [FromQuery] int? espb = null, 
            [FromQuery] int? semestar = null, 
            [FromQuery] int? godina = null, 
            [FromQuery] string? tip = null)
        {
            try
            {
                var rezultati = await _service.PreporukaPredmetaPoMaterijalima(espb, semestar, godina, tip, godinaMaterijala);
                return Ok(rezultati);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Greska u beku: {ex.Message}");
            }
        }

        [HttpGet("preporuka-prakticni-deo-poeni")]
        public async Task<IActionResult> GetPreporukaPoPraktPoenima(
            [FromQuery] int? espb = null, 
            [FromQuery] int? semestar = null, 
            [FromQuery] int? godina = null, 
            [FromQuery] string? tip = null)
        {
            try
            {
                var rezultati = await _service.PreporukaPredmetaPoPraktPoenima(espb, semestar, godina, tip);
                return Ok(rezultati);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Greska u beku: {ex.Message}");
            }
        }
    }*/

}