using Application.Feature.Command.User.Create;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
[Route("/api/[controller]/[action]")]
public class AuthController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Login()
    {
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest)
    {
        return Ok("aaaaaaa");
    }
}