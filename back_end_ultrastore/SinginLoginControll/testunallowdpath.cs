
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;


[ApiController]
[Route("/api/[controller]")]
public class Tetsunpathalloed : ControllerBase
{
    [HttpGet("tset")]
    public async Task<ActionResult> test()
    {
        Console.WriteLine("is arrived");
        return Ok(false);
    }
}
