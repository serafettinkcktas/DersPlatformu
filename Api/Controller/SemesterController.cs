using Application.Feature.Command.Semester.Create;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
public class SemesterController(ISender sender) : BaseController(sender)
{
    private readonly ISender _sender = sender;

    [HttpPost]
    public async Task<IActionResult> CreateSemester(CreateSemesterRequest request,CancellationToken cancellationToken)
    {
        var response = await _sender.Send(request,cancellationToken);
        return Ok(response);
    }
    
}