using Microsoft.AspNetCore.Mvc;

namespace API_REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { message = "Hello World!" });
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public IActionResult Post([FromBody] object data)
    {
        return Ok( new { message = $"Recieved: {data}" });
    }
}