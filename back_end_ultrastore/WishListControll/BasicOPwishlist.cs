using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using OpenAI.Interfaces;
using OpenAI.ObjectModels.RequestModels;
using OpenAI.ObjectModels;
using System.Text.Json;
using RabbitMQ.Client;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client.Exceptions;
using Twilio.TwiML.Voice;
using System.Security.Principal;
[ApiController]
[Route("/api/[controller]")]
public class WishListBascOP : ControllerBase


{
    protected readonly ApplicationDbContext _applicationDbContext;
    protected readonly UserManager<User> _userManager;
    public WishListBascOP(ApplicationDbContext applicationDbContext,
    UserManager<User> userManager
    )
    {
        _applicationDbContext = applicationDbContext;
        _userManager = userManager;
    }
    [HttpPost("addPtoWithlist")]
    public async Task<ActionResult> AddProductWishlist([FromQuery] int IdPRODUT)
    {
        string userName = User.Identity.Name;
        var FindUser = await _userManager.FindByNameAsync(userName);
        var FindProduct = await _applicationDbContext.Products.FindAsync(IdPRODUT);
        if (FindProduct != null)
        {
            var wishList = await _applicationDbContext.WishList.AddAsync(new WishList
            {
                UserId = FindUser.Id,
                Productid = FindProduct.Id,
                User = FindUser,
                Product = FindProduct

            });
            WishList wishList1 = wishList.Entity;
            await _applicationDbContext.SaveChangesAsync(); 
            var FoundisAdd = _applicationDbContext.WishList.FindAsync(wishList1.Id);

            if (FoundisAdd != null)
            {

                return Ok(wishList1);
            }
            else
            {
                return BadRequest("The product not  add to your wishList ");

            }
        }

        return BadRequest("Product Not found");
    }



    [HttpGet("isAuthorizedUser")]
    public bool isAuthorized()
    {
        return true;
    }


[HttpDelete("DelateOneobkect")]
public   string DelateProduct([FromQuery] int IdWishitem)
{
    try
    {
        var entity =  _applicationDbContext.WishList.Find(IdWishitem);
        if (entity == null)
            return "Item not found";

        _applicationDbContext.WishList.Remove(entity);
         _applicationDbContext.SaveChangesAsync();

        return "Deleted successfully";
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error in delete: " + ex.Message);
        return  "Server Error: " + ex.Message ;
    }
}
}
