using Application.Feature.Command.Semester.Close;
using Application.Feature.Command.Semester.Create;
using Application.Feature.Command.Semester.Reopen;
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

    [HttpPost("{id:guid}")]
    public async Task<IActionResult> CloseSemester(Guid id, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new CloseSemesterRequest(id), cancellationToken);
        return Ok(response);
    }

    [HttpPost("{id:guid}")]
    public async Task<IActionResult> ReopenSemester(Guid id, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new ReopenSemesterRequest(id), cancellationToken);
        return Ok(response);
    }

}