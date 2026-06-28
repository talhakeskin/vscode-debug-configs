using Microsoft.AspNetCore.Mvc;

namespace ApiZ.Controllers;

[ApiController]
[Route("test")]
public class TestController : ControllerBase
{
    [HttpGet("")]
    public string Get()
    {
        return "ApiZ test endpoint";
    }
}
