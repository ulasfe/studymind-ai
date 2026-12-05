
using Microsoft.AspNetCore.Mvc;

namespace StudyMind.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Status = "Healthy",
            Application = "StudyMind AI",
            Version = "1.0.0"
        });
    }
}
