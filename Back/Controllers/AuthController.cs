using Microsoft.AspNetCore.Mvc;
using Back.Models;
using Back.Services;

namespace Back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly StudentService _studentService;

        public AuthController(StudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (req.BrIndeksa == "admin" && req.Sifra == "admin123")
            {
                return Ok(new { role = "Admin" });
            }

            var student = await _studentService.LoginStudentAsync(req.BrIndeksa, req.Sifra);
            if (student == null)
                return Unauthorized(new { message = "Pogrešan broj indeksa ili šifra." });

            return Ok(new { role = "Student", studentId = student.Id, brIndeksa = student.BrIndeksa, ime = student.Ime });
        }
    }
}
