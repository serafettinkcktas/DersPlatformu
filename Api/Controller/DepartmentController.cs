using Application.Feature.Command.Department.Create;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
public class DepartmentController : BaseController
{
    [HttpPost]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentRequest request)
    {
        return Ok();
    }
}