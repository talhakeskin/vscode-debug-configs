using Microsoft.AspNetCore.Mvc;

namespace ApiY.Controllers;

[ApiController]
[Route("test")]
public class TestController : ControllerBase
{
    [HttpGet("")]
    public string Get()
    {
        return "ApiY test endpoint";
    }
}
