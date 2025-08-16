//Querys

using System.Threading.Tasks;
using Amazon.IdentityManagement.Model;
using HotChocolate.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Twilio.Http;
using Twilio.TwiML.Voice;
public class Query
{

    private readonly IHttpContextAccessor _httpContextAccessor;
    public Query(IHttpContextAccessor httpContextAccessor
    )
    {
        _httpContextAccessor = httpContextAccessor;
    }

    [AllowAnonymous]
    public List<Product> allproduct([Service] ApplicationDbContext db)
    {
        var product = db.Products
        .ToList();
        Console.WriteLine("IS GETED ALL PRODUCT");
        return product;
    }

    [Authorize("primary")]
    public async Task<List<WishList>> UserWisglst([Service] ApplicationDbContext db
           , [Service] IServiceProvider serviceProvider)
    {

        string userName = _httpContextAccessor.HttpContext.User.Identity.Name;
        Console.WriteLine("Nmae User:" + userName);
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

        var userIDget = await userManager.FindByNameAsync(userName);
        if (userIDget != null)
        {
            var wishListUser = db.WishList
               .Where(entity => entity.UserId == userIDget.Id)
               .Include(w => w.Product)
                   .ThenInclude(p => p.AttributeValues)
                       .ThenInclude(av => av.CategoryAttribute)
               .Include(w => w.Product)
                   .ThenInclude(p => p.ProductDetails)
               .Include(w => w.Product)
                   .ThenInclude(p => p.ProductThing)
               .ToList();
            return wishListUser;
        }
        else
        {
            return null;
        }
    }


    [Authorize("primary")]

    public async Task<User> getALLnfo([Service] ApplicationDbContext db
           , [Service] IServiceProvider serviceProvider)
    {

        string userName = _httpContextAccessor.HttpContext.User.Identity.Name;
        Console.WriteLine("Nmae User:" + userName);
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

        var userIDget = await userManager.FindByNameAsync(userName);


        if (userIDget != null)
        {
            return userIDget;
        }
        else
        {
            return null;
        }


    }


    [AllowAnonymous]
    public Product gettheproduct(int id, [Service] ApplicationDbContext db)
    {

        Console.WriteLine("get product:" + id);
        var Produc = db.Products.Where((p) => p.Id == id)
               .Include(w => w.AttributeValues)
                   .ThenInclude(p => p.CategoryAttribute)
               .Include(w => w.ProductThing)
               .Include(w => w.ProductDetails)
                   .ThenInclude(p => p.Category).First();

        return Produc;



    }

    [Authorize]
    public async Task<List<CartUser>> getCartUser([Service] ApplicationDbContext db
           , [Service] IServiceProvider serviceProvider)
    {
        string userName = _httpContextAccessor.HttpContext.User.Identity.Name;
        Console.WriteLine("Nmae User:" + userName); 
        
  var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

        var userIDget = await userManager.FindByNameAsync(userName);
        if (userIDget != null)
        {
            var ListItemCart = db.CartUser.Where((e) => e.UserId == userIDget.Id)
            .Include((e) => e.Product)
              .ThenInclude((e) => e.ProductThing)
            .Include((e) => e.Product)
            .ThenInclude((e) => e.ProductDetails)
            .ThenInclude((e) => e.Category)
            .Include((e) => e.Product.AttributeValues)
            .ThenInclude((e) => e.CategoryAttribute)
            .Include((p) => p.Product).ToList();

            return ListItemCart;
        }
        else
        {
            return null;
        }
    } 

}