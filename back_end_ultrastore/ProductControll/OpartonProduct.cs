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
[ApiController]
[Route("/api/[controller]")]
public class ProductOP : ControllerBase
{
    private readonly IConnectionFactory _connectionFactory;

    private readonly AccountConncloudinary _accountConn;
    private readonly ApplicationDbContext _applicationDbContext;

    public ProductOP(IConnectionFactory connectionFactory, AccountConncloudinary accountConn
    , ApplicationDbContext applicationDbContext)
    {
        _connectionFactory = connectionFactory;
        _accountConn = accountConn;
        _applicationDbContext = applicationDbContext;
    }


    [AllowAnonymous]
    [HttpPost("AddProduct")]
    public async Task<ActionResult> AddProduct([FromBody] Productadd productadd)
    {
          Cloudinary cloudinary = new Cloudinary(_accountConn.accountMake());
      string basePath = @"C:\Users\LENOVO\Desktop\ultrastore\AdminService\backenadmine\storage\app\public\";
string fileName = productadd.ImgeName;

string fullPath = System.IO.Path.Combine(basePath, fileName);
var uploadParams = new ImageUploadParams()
        {
            File = new FileDescription(fullPath)
        };
    try
    {
    var uploadResult = cloudinary.Upload(uploadParams);

            if (uploadResult.Error != null)
            {
                return BadRequest("❌ خطأ: " + uploadResult.Error.Message);
            }
            else
            {
                string imageUrl = uploadResult.SecureUrl.ToString();

                Product newProduct = new Product
                {
                    NameProduct = productadd.NameProduct,
                    Description = productadd.Description,
                    Count = productadd.Count,
                    Price = productadd.Price

                };

                await _applicationDbContext.Products.AddAsync(newProduct);

                Category category = new Category
                {
                    NameCategory = productadd.Category.NameCategory
                };
                await _applicationDbContext.Categories.AddAsync(category);


                ProductDetails productDetails = new ProductDetails
                {
                    Product = newProduct,
                    Brand = productadd.ProductDetails.Brand,
                    Category = category
                };
                await _applicationDbContext.ProductDetails.AddAsync(productDetails);

                ProductThing productThing = new ProductThing
                {
                    Product = newProduct,
                    ImageURL = imageUrl
                };
                await _applicationDbContext.ProductThing.AddAsync(productThing);
                IList<attrkeyvalue> listatt = new List<attrkeyvalue>();

                foreach (var item in productadd.Attributes)
                {
                    var key = item.Key;
                    var value = item.Value;

                    var categoryAttribute = new CategoryAttribute
                    {
                        Key = key,
                        Category = category
                    };
                    await _applicationDbContext.CategoryAttributes.AddAsync(categoryAttribute);

                    var attributeValue = new AttributeValue
                    {
                        CategoryAttribute = categoryAttribute,
                        Product = newProduct,
                        Value = value
                    };
                    await _applicationDbContext.AttributeValues.AddAsync(attributeValue);
                    listatt.Add(new attrkeyvalue
                    {
                        Key = key,
                       Value = value
                    });
                }

                try
                {
                    await _applicationDbContext.SaveChangesAsync();
                     var dataSerachEngine = new dataqueue
                     {
                         IdProduct = newProduct.Id,
                         NameProduct = newProduct.NameProduct,
                         Description = newProduct.Description,
                         Price = newProduct.Price,
                         IdCategory = category.Id,
                         NameCategory = category.NameCategory,
                         Brand = productDetails.Brand,
                         attributes = listatt.ToList()
                    
                         
                     };
                     
                    var channel = await _connectionFactory.CreateConnectionAsync();
                    var props = new BasicProperties();
                    props.DeliveryMode = DeliveryModes.Persistent;

                    var Model = await channel.CreateChannelAsync();
                    var dataser = JsonSerializer.Serialize(dataSerachEngine);

                    var body = Encoding.UTF8.GetBytes(dataser);
                    try
                    {
                        await Model.BasicPublishAsync("", "addProduct", mandatory: true, basicProperties: props, body);
                        return Ok("is ctreted and senndnf to seran engn");
                    }
                    catch (RabbitMQClientException ex)
                    {
                        Console.WriteLine("Error saving changes: " + ex.Message);
                    }
                 }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine("Error saving changes: " + ex.Message);
                }
 

 

                
                    

                return Ok(productadd);
    }
    }
   catch (Exception ex)
   {
   return BadRequest("❗ استثناء: " + ex.Message);
    }



    }
    
}
