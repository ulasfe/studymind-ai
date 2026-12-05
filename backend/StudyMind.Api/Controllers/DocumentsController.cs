using Microsoft.AspNetCore.Mvc;
namespace StudyMind.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    [HttpPost]
    public IActionResult Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file provided.");

        return Ok(new
        {
            Message = "File received successfully",
            FileName = file.FileName
        });
    }
}