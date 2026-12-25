using Application.Feature.Command.User.Create;
using Application.Feature.Query.User.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
[Route("/api/[controller]/[action]")]
public class AuthController(ISender sender) : BaseController(sender)
{
    private readonly ISender _sender = sender;

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(request, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(registerRequest, cancellationToken);
        return Ok(response);
    }
}
