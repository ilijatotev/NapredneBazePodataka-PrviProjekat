using Microsoft.AspNetCore.Mvc;
using Neo4j.Driver;


[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly IDriver _driver;
    public TestController(IDriver driver)
    {
        _driver = driver;
    }


    [HttpGet("ping")]
    public async Task<IActionResult> Ping()
    {
        try
        {
            await _driver.VerifyConnectivityAsync();
            return Ok("Uspesno povezivanje");
        }
        catch(Exception ex)
        {
            return BadRequest($"Greska u povezivanju: {ex.Message}");
        }
    }
}