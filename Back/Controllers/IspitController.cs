using Microsoft.AspNetCore.Mvc;
using Back.Services;
using Back.Models;

namespace Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IspitController : ControllerBase
    {
        private readonly IspitService _ispitService;

        public IspitController(IspitService ispitService)
        {
            _ispitService = ispitService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetIspit(int id)
        {
            var ispit = await _ispitService.GetIspitById(id);
            if (ispit == null) return NotFound($"ispit sa ID-jem {id} nije pronadjen.");
            return Ok(ispit);
        }

        [HttpPost("add/{predmetId}")]
        public async Task<IActionResult> AddIspit([FromBody] Ispit ispit, int predmetId)
        {
            try
            {
                await _ispitService.CreateIspit(ispit, predmetId);
                return Ok("ispit kreiran i povezan sa predmetom.");
            }
            catch (Exception ex)
            {
                return BadRequest($"greska pri kreiranju ispita: {ex.Message}");
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateIspit([FromBody] Ispit ispit)
        {
            try
            {
                await _ispitService.UpdateIspit(ispit);
                return Ok("azurirano");
            }
            catch (Exception ex)
            {
                return BadRequest($"greska pri azuriranju: {ex.Message}");
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteIspit(int id)
        {
            try
            {
                await _ispitService.DeleteIspit(id);
                return Ok("obrisano");
            }
            catch (Exception ex)
            {
                return BadRequest($"greska pri brisanju: {ex.Message}");
            }
        }
    
        [HttpGet("vratiSveIspite")]
        public async Task<IActionResult> VratiSveIspite()
        {
            try
            {
                var ispiti = await _ispitService.VratiSveIspite();
                return Ok(ispiti);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja ispita: {ex.Message}");
            }
        }

    }
}