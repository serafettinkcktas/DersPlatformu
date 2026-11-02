using Application.Feature.Command.User.Create;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
[Route("/api/[controller]/[action]")]
public class AuthController(ISender sender) : BaseController(sender)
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