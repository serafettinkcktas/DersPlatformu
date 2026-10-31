using Application.Feature.Command.Faculty.Create;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
public class FacultyController : BaseController
{
    [HttpPost]
    public async Task<IActionResult> CreateFaculty(CreateFacultyRequest request)
    {
        return Ok();
    }
    
    
}