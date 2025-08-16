

using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
[Authorize(Policy ="primary")]
[ApiController]
[Route("api/[controller]")]
public class lognProcces : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
          Console.WriteLine("Authorization Header: " + Request.Headers["Authorization"].FirstOrDefault());
        Console.WriteLine("User.Identity.IsAuthenticated: " + User.Identity?.IsAuthenticated);

        return Ok("Authorized Access");
    }
}