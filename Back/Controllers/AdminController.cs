using Microsoft.AspNetCore.Mvc;
using Back.Services;
using System;
using System.Threading.Tasks;
using Back.DTOs;

namespace Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly AdminService _adminService;

        public AdminController(AdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("upisi-studenta")]
        public async Task<IActionResult> UpisiStudenta([FromBody] UpisiStudentaDto dto)
        {
            var res = await _adminService.UpisiStudentaNaPredmet(dto.StudentId, dto.PredmetId, dto.Godina);
            return Ok(new { Updated = res });
        }

        [HttpDelete("ponisti-upis/{studentId}/{predmetId}")]
        public async Task<IActionResult> PonistiUpis([FromRoute] int studentId, [FromRoute] int predmetId)
        {
            var res = await _adminService.PonistiUpisNaPredmetAsync(studentId, predmetId);
            return Ok(new { Deleted = res });
        }

        [HttpPost("evidentiraj-rezultat")]
        public async Task<IActionResult> EvidentirajRezultat([FromBody] EvidentirajRezultatDto dto)
        {
            var res = await _adminService.EvidentirajRezultat(dto.StudentId, dto.IspitId, dto.Bodovi, dto.Ocena);
            return Ok(new { Updated = res });
        }

        [HttpDelete("obrisi-ocenu/{studentId}/{ispitId}")]
        public async Task<IActionResult> ObrisiOcenu([FromRoute] int studentId, [FromRoute] int ispitId)
        {
            var res = await _adminService.ObrisiOcenuAsync(studentId, ispitId);
            return Ok(new { Deleted = res });
        }

        [HttpPost("unesi-bodove-po")]
        public async Task<IActionResult> UnesiBodovePO([FromBody] UnesiBodovePODto dto)
        {
            var res = await _adminService.UnesiBodovePO(dto.StudentId, dto.PoId, dto.Bodovi);
            return Ok(new { Updated = res });
        }

        [HttpDelete("obrisi-bodove-po/{studentId}/{poId}")]
        public async Task<IActionResult> ObrisiBodovePO([FromRoute] int studentId, [FromRoute] int poId)
        {
            var res = await _adminService.ObrisiBodovePOAsync(studentId, poId);
            return Ok(new { Deleted = res });
        }

        [HttpPost("bavi-se")]
        public async Task<IActionResult> BaviSe([FromBody] BaviSeDto dto)
        {
            var res = await _adminService.BaviSeAsync(dto.StudentId, dto.OblastId, dto.OcenaInteresovanje, dto.OcenaRazumevanje, dto.Datum);
            return Ok(new { Updated = res });
        }

        [HttpDelete("obrisi-bavi-se/{studentId}/{oblastId}")]
        public async Task<IActionResult> ObrisiBaviSe([FromRoute] int studentId, [FromRoute] int oblastId)
        {
            var res = await _adminService.ObrisiBaviSeAsync(studentId, oblastId);
            return Ok(new { Deleted = res });
        }


        [HttpPost("dodaj-pokrivanje-oblasti")]
        public async Task<IActionResult> Pokriva([FromBody] PokrivaDto dto)
        {
            var res = await _adminService.PokrivaAsync(dto.PredmetId, dto.OblastId, dto.Weight, dto.Required, dto.Dubina);
            return Ok(new { Updated = res });
        }

        [HttpDelete("obrisi-pokrivanje-oblasti/{predmetId}/{oblastId}")]
        public async Task<IActionResult> ObrisiPokriva([FromRoute] int predmetId, [FromRoute] int oblastId)
        {
            var res = await _adminService.ObrisiPokrivaAsync(predmetId, oblastId);
            return Ok(new { Deleted = res });
        }

        [HttpPost("dodaj-materijal-u-predmet")]
        public async Task<IActionResult> Sadrzi([FromBody] SadrziMaterijalDto dto)
        {
            var res = await _adminService.SadrziAsync(dto.PredmetId, dto.MaterijalId, dto.Zvanican, dto.Importance, dto.Godina, dto.Akreditacija);
            return Ok(new { Updated = res });
        }

        [HttpDelete("obrisi-materijal-iz-predmeta/{predmetId}/{materijalId}")]
        public async Task<IActionResult> ObrisiSadrzi([FromRoute] int predmetId, [FromRoute] int materijalId)
        {
            var res = await _adminService.ObrisiSadrziAsync(predmetId, materijalId);
            return Ok(new { Deleted = res });
        }

        [HttpPost("povezi-predmete")]
        public async Task<IActionResult> NadovezujeSe([FromBody] NadovezujeSeDto dto)
        {
            var res = await _adminService.NadovezujeSeAsync(dto.IdSledeci, dto.IdPrethodni, dto.Mandatory, dto.Obnavlja);
            return Ok(new { Updated = res });
        }

        [HttpDelete("obrisi-vezu-predmeta/{idSledeci}/{idPrethodni}")]
        public async Task<IActionResult> ObrisiNadovezujeSe([FromRoute] int idSledeci, [FromRoute] int idPrethodni)
        {
            var res = await _adminService.ObrisiNadovezujeSeAsync(idSledeci, idPrethodni);
            return Ok(new { Deleted = res });
        }

        [HttpPost("materijal-obradjuje-oblast")]
        public async Task<IActionResult> Obradjuje([FromBody] ObradjujeDto dto)
        {
            var res = await _adminService.ObradjujeAsync(dto.MaterijalId, dto.OblastId, dto.Dubina, dto.Coverage);
            return Ok(new { Updated = res });
        }

        [HttpDelete("obrisi-obradu-oblasti/{materijalId}/{oblastId}")]
        public async Task<IActionResult> ObrisiObradjuje([FromRoute] int materijalId, [FromRoute] int oblastId)
        {
            var res = await _adminService.ObrisiObradjujeAsync(materijalId, oblastId);
            return Ok(new { Deleted = res });
        }

//preporuka
        [HttpGet("najbolji-rok/{predmetId}")]
        public async Task<IActionResult> GetNajboljiRok(int predmetId)
        {
            var rezultat = await _adminService.VratiNajboljiRokZaPredmet(predmetId);
            if (rezultat == null)
            {
                return NotFound("nema podataka o ispitima i prolaznosti za ovaj predmet");
            }
            return Ok(rezultat);
        }

        [HttpPost("povezi-sa-predmetom")]
        public async Task<IActionResult> PoveziIspit([FromBody] PoveziIspitDto dto)
        {
            var res = await _adminService.PoveziIspitSaPredmetom(dto.IspitId, dto.PredmetId);
            return Ok(new { Updated = res });
        }

        [HttpDelete("obrisi-vezu-sa-predmetom/{ispitId}/{predmetId}")]
        public async Task<IActionResult> ObrisiVezu([FromRoute] int ispitId, [FromRoute] int predmetId)
        {
            var res = await _adminService.ObrisiVezuIspitPredmetAsync(ispitId, predmetId);
            return Ok(new {Deleted = res });
        }

        [HttpPost("povezi-predmet-obavezu/{predmetId}/{obavezaId}")]
        public async Task<IActionResult> Povezi([FromRoute] int predmetId, [FromRoute] int obavezaId)
        {
            var res = await _adminService.PoveziPredmetIObavezuAsync(predmetId, obavezaId);
            return Ok(new {Updated = res});
        }

        [HttpDelete("obrisi-vezu-predmet-obaveza/{predmetId}/{obavezaId}")]
        public async Task<IActionResult> Obrisi([FromRoute] int predmetId, [FromRoute] int obavezaId)
        {
            var res = await _adminService.ObrisiVezuPredmetObavezaAsync(predmetId, obavezaId);
            return Ok(new {Deleted = res});
        }

/*
        [HttpGet("{predmetId}/najaktuelniji-materijali")]
        public async Task<IActionResult> GetNajaktuelnijiMaterijali(int predmetId)
        {
            var materijali = await _adminService.VratiNajaktuelnijeMaterijale(predmetId);
            
            if (materijali == null || materijali.Count == 0)
                return NotFound("Nema pronađenih materijala za ovaj predmet.");

            return Ok(materijali);
        }
*/

        [HttpGet("{id}/srodni-i-nastavak")]
        public async Task<IActionResult> GetSrodniPodaci(int id)
        {
            var istaOblast = await _adminService.VratiPredmeteSaIstomOblascu(id);
            var sledeci = await _adminService.VratiSledecePredmete(id);

            return Ok(new {
                SlicniPoOblastima = istaOblast,
                PreporuceniNastavak = sledeci
            });
        }
    }
}