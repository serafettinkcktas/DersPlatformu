using Application.Feature.Command.Faculty.Create;
using Application.Feature.Command.Faculty.Delete;
using Application.Feature.Query.Faculty.GetAll;
using Application.Feature.Query.Faculty.GetById;
using Application.Feature.Query.Faculty.Search;
using Domain.Enum;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
public class FacultyController(ISender sender) : BaseController(sender)
{
    private readonly ISender _sender = sender;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new GetFacultyByIdRequest(id), cancellationToken);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Rol.YONETICI))]
    [HttpPost]
    public async Task<IActionResult> CreateFaculty(CreateFacultyRequest request, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllFaculties(CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new GetAllFacultiesRequest(), cancellationToken);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Rol.YONETICI))]
    [HttpDelete]
    public async Task<IActionResult> DeleteFaculty([FromBody]DeleteFacultyRequest request, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(request, cancellationToken);
        return Ok(response);
        
    }

    [HttpGet]
    public async Task<IActionResult> SearchFaculty([FromQuery] string? query, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new SearchFacultyRequest(query), cancellationToken);
        return Ok(response);
    }
    
}