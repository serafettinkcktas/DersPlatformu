using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

[ApiController]
[Route("/api/[controller]/[action]")]
public class BaseController(ISender sender) : ControllerBase
{
    
}

