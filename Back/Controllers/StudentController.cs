using Microsoft.AspNetCore.Mvc;
using Back.Services;
using Back.Models;

namespace Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _studentService;

        public StudentsController(StudentService studentProvider)
        {
            _studentService = studentProvider;
        }

        [HttpGet("vratiSveStudente")]
        public async Task<IActionResult> VratiSveStudente()
        {
            try
            {
                var studenti = await _studentService.VratiSveStudente();
                return Ok(studenti);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja studenata: {ex.Message}");
            }
        }

        [HttpGet("vratiStudentaPoId/{id}")]
        public async Task<IActionResult> VratiStudentaPoId(int id)
        {
            try
            {
                var student = await _studentService.VratiStudentaPoId(id);
                if (student == null)
                    return NotFound($"Student sa ID={id} ne postoji.");

                return Ok(student);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja studenta: {ex.Message}");
            }
        }

        [HttpGet("vratiStudentePoGodini/{godina}")]
        public async Task<IActionResult> VratiStudentePoGodini(int godina)
        {
            try
            {
                var studenti = await _studentService.VratiStudentePoGodini(godina);

                if (studenti == null || !studenti.Any())
                    return NotFound($"Ne postoje studenti na {godina}. godini.");

                return Ok(studenti);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja studenata: {ex.Message}");
            }
        }

        [HttpGet("vratiStudentePoSmeru/{smer}")]
        public async Task<IActionResult> VratiStudentePoSmeru(string smer)
        {
            try
            {
                var studenti = await _studentService.VratiStudentePoSmeru(smer);

                if (studenti == null || !studenti.Any())
                    return NotFound($"Ne postoje studenti na {smer} smeru.");

                return Ok(studenti);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja studenata: {ex.Message}");
            }
        }
        
        [HttpPost("dodajStudenta")]
        public async Task<IActionResult> DodajStudenta([FromBody] Student student)
        {
            if (student == null) return BadRequest("Student nije prosleđen.");
            if (string.IsNullOrWhiteSpace(student.Ime)) return BadRequest("Ime je obavezno.");

            var newId = await _studentService.DodajStudenta(student);

            student.Id = newId;
            return Ok(new { message = "Student uspešno dodat.", id = newId, student });
        }

        [HttpPut("updateStudenta/{id}")]
        public async Task<IActionResult> UpdateStudenta(int id, [FromBody] Student student)
        {
            try
            {
                if (student == null)
                    return BadRequest("Student nije prosleđen.");

                if (student.Id != 0 && student.Id != id)
                    return BadRequest("ID u ruti i u telu zahteva se ne poklapaju.");

                student.Id = id;

                // proveri da li postoji
                var existing = await _studentService.VratiStudentaPoId(id);
                if (existing == null)
                    return NotFound($"Student sa ID={id} ne postoji.");

                await _studentService.UpdateStudenta(student);
                return Ok("Student uspešno ažuriran.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom ažuriranja studenta: {ex.Message}");
            }
        }

        [HttpDelete("obrisiStudenta/{id}")]
        public async Task<IActionResult> ObrisiStudenta(int id)
        {
            try
            {
                var existing = await _studentService.VratiStudentaPoId(id);
                if (existing == null)
                    return NotFound($"Student sa ID={id} ne postoji.");

                await _studentService.ObrisiStudenta(id);
                return Ok("Student uspešno obrisan.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom brisanja studenta: {ex.Message}");
            }
        }

        [HttpGet("{id}/polozeni")]
        public async Task<IActionResult> GetPolozeni(int id) => Ok(await _studentService.VratiPolozeneIspite(id));

        [HttpGet("{id}/slusa")]
        public async Task<IActionResult> GetSlusa(int id) => Ok(await _studentService.VratiPredmeteKojeSlusa(id));

        [HttpGet("{id}/istorija-ispita")]
        public async Task<IActionResult> GetIstorija(int id) => Ok(await _studentService.VratiIstorijuIzlazaka(id));

        [HttpGet("{id}/predispitne-rezultati")]
        public async Task<IActionResult> GetPredispitne(int id) => Ok(await _studentService.VratiRezultatePredispitnih(id));
    }
}
