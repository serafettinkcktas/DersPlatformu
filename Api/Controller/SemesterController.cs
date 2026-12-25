using Application.Feature.Command.Semester.Close;
using Application.Feature.Command.Semester.Create;
using Application.Feature.Command.Semester.Reopen;
using Application.Feature.Query.Semester.GetAll;
using Domain.Enum;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
public class SemesterController(ISender sender) : BaseController(sender)
{
    private readonly ISender _sender = sender;

    [Authorize(Roles = nameof(Rol.YONETICI))]
    [HttpPost]
    public async Task<IActionResult> CreateSemester(CreateSemesterRequest request,CancellationToken cancellationToken)
    {
        var response = await _sender.Send(request,cancellationToken);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Rol.YONETICI))]
    [HttpPost("{id:guid}")]
    public async Task<IActionResult> CloseSemester(Guid id, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new CloseSemesterRequest(id), cancellationToken);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Rol.YONETICI))]
    [HttpPost("{id:guid}")]
    public async Task<IActionResult> ReopenSemester(Guid id, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new ReopenSemesterRequest(id), cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllSemesters(CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new GetAllSemestersRequest(), cancellationToken);
        return Ok(response);
    }

}