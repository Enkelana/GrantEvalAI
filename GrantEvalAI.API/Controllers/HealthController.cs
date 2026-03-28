using Microsoft.AspNetCore.Mvc;

namespace GrantEvalAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            message = "GrantEval AI API is running.",
            utcTime = DateTime.UtcNow
        });
    }
}
