using Application.Feature.Command.Department.Create;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
public class DepartmentController(ISender sender) : BaseController(sender)
{
    [HttpPost]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentRequest request)
    {
        return Ok();
    }
}