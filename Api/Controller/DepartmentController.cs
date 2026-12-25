using Application.Feature.Command.Department.Create;
using Application.Feature.Command.Department.Delete;
using Application.Feature.Query.Department.GetAll;
using Application.Feature.Query.Department.GetByFacultyId;
using Application.Feature.Query.Department.GetById;
using Application.Feature.Query.Department.Search;
using Domain.Enum;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
public class DepartmentController(ISender sender) : BaseController(sender)
{
    private readonly ISender _sender = sender;
    [Authorize(Roles = nameof(Rol.YONETICI))]
    [HttpPost]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentRequest request,  CancellationToken cancellationToken)
    {
        var response = await _sender.Send(request,cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _sender.Send(new GetByDepartmentIdRequest(id),cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDepartments(CancellationToken cancellationToken)
    {
        GetAllDepartmentsRequest request = new GetAllDepartmentsRequest();
        var response = await _sender.Send(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetDepartmentsByFacultyId(Guid facultyId, CancellationToken cancellationToken)
    {
        GetDepartmentsByFacultyIdRequest request = new GetDepartmentsByFacultyIdRequest(facultyId);
        var response = await _sender.Send(request,cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> SearchDepartments([FromQuery] SearchDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(request, cancellationToken);
        return Ok(response);
    }

    [Authorize(Roles = nameof(Rol.YONETICI))]
    [HttpDelete]
    public async Task<IActionResult> DeleteDepartment([FromBody] DeleteDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _sender.Send(request,cancellationToken);
        return Ok(response);
    }
}