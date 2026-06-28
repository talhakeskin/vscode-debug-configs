using Microsoft.AspNetCore.Mvc;

namespace ApiX.Controllers;

[ApiController]
[Route("test")]
public class TestController : ControllerBase
{
    [HttpGet("")]
    public string Get()
    {
        return "ApiX test endpoint";
    }
}
