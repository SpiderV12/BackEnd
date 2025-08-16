using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;

[AllowAnonymous]
[ApiController]
[Route("/api/[controller]")]
public class ChatBootDefaultKnowledge : ControllerBase
{
    //I Used here N&N by make request to this to get file inside it all product then put this file to Chatboot like data
    public ApplicationDbContext _product { get; set; }
    public ChatBootDefaultKnowledge(ApplicationDbContext product) {
        _product = product;
     }
     
    [HttpGet("allproductsToFileJSON")] 
    public IActionResult GetAllToFileJSON()
    {
        var allprodu = _product.Products.Select(p =>
         new
         {
             p.Id,
             p.NameProduct,
             p.Description,
            p.Price
         }
        );
        return Ok(allprodu);

    }
}