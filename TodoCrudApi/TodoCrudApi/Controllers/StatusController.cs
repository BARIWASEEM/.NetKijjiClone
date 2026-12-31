using Microsoft.AspNetCore.Mvc;

namespace TodoCrudApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            service = "TodoCrudApi",
            status = "healthy",
            utc = DateTime.UtcNow
        });
    }
}