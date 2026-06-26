using Microsoft.AspNetCore.Mvc;
using Back.Services;
using Back.Models;

namespace Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredispitneObavezeController : ControllerBase
    {
        private readonly PredispitneObavezeService _poService;

        public PredispitneObavezeController(PredispitneObavezeService poService)
        {
            _poService = poService;
        }

        [HttpGet("predmet/{predmetId}")]
        public async Task<IActionResult> GetPoPredmetu(int predmetId)
        {
            var rezultati = await _poService.GetPoPredmetu(predmetId);
            return Ok(rezultati);
        }

        [HttpPost("add/{predmetId}")]
        public async Task<IActionResult> AddPredispitneObaveze([FromBody] PredispitneObaveze po, int predmetId)
        {
            try
            {
                await _poService.CreatePredispitneObaveze(po, predmetId);
                return Ok("Predispitna obaveza uspešno kreirana i povezana sa predmetom.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom kreiranja: {ex.Message}");
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdatePredispitneObaveze([FromBody] PredispitneObaveze po)
        {
            try
            {
                await _poService.UpdatePredispitneObaveze(po);
                return Ok("Predispitna obaveza ažurirana.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom ažuriranja: {ex.Message}");
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeletePredispitneObaveze(int id)
        {
            try
            {
                await _poService.DeletePredispitneObaveze(id);
                return Ok("Predispitna obaveza obrisana.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom brisanja: {ex.Message}");
            }
        }
    
        [HttpGet("vratiSvePredispitneObaveze")]
        public async Task<IActionResult> VratiSvePredispitneObaveze()
        {
            try
            {
                var predispitneObaveze = await _poService.VratiSvePredispitneObaveze();
                return Ok(predispitneObaveze);
            }
            catch (Exception ex)
            {
                return BadRequest($"Greška prilikom čitanja predispitni obaveza: {ex.Message}");
            }
        }
    }
}