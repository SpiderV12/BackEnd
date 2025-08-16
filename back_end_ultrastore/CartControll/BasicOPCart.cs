using CloudinaryDotNet;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Twilio.Rest.Serverless.V1.Service.Environment;
[ApiController]
[Route("/api/[controller]")]
public class Cart : ControllerBase
{
        private readonly ApplicationDbContext _applicationDbContext;
    private readonly UserManager<User> _userManager;


    public Cart(ApplicationDbContext applicationDbContext,
    UserManager<User> userManager)
    {
        _applicationDbContext = applicationDbContext;
        _userManager = userManager;
   }
    [HttpPost("addTOCart")]
    public async Task<ActionResult> AddToCart([FromBody] CartDto cartDto)
    {
        var nameUser = User.Identity.Name;
        var findUser = await _userManager.FindByNameAsync(nameUser);
        if (findUser != null)
        {
            var findProduct = await _applicationDbContext.Products.FindAsync(cartDto.idprouct);
            if (findProduct != null)
            {
                var newItemainCart =await _applicationDbContext.CartUser.AddAsync(new CartUser
                {
                    UserId = findUser.Id,
                    Productid = findProduct.Id,
                    User = findUser,
                    Product = findProduct
                });
                try
                {
                    await _applicationDbContext.SaveChangesAsync();
                    return Ok("is Saved");
                }
                catch
                {
                    return BadRequest("try agn");
                }

            }
            else
            {
                return BadRequest("NOT Found Product");

            }
         }
        else
        {
            return BadRequest("NOT AUNT User");
        }

    }
     [HttpGet("IsAuthed")]
    public bool IsAuthed()
    {
        return true;

    }


}