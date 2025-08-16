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
public class Profile : ControllerBase
{
    private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();
    protected readonly UserManager<User> _manager;
    protected ApplicationDbContext _applicationDbContext;
    public Profile(UserManager<User> userManager,
    ApplicationDbContext applicationDbContext)
    {
        _manager = userManager;
        _applicationDbContext = applicationDbContext;
    }

    [HttpGet("isAuthented")]
    public bool isAuthented()
    {
        return true;
    }

    [HttpPost("ChangePaaword")]
    public async Task<ActionResult> ChangePassword([FromBody] Newpass newpass)
    {

        var UserName = User.Identity.Name;
        var FoundUser = await _manager.FindByNameAsync(UserName);
        if (FoundUser != null)
        {
            var token = await _manager.GeneratePasswordResetTokenAsync(FoundUser);
            var result = await _manager.ResetPasswordAsync(FoundUser, token, newpass.newpass);
            if (result.Succeeded)
            {
                return Ok("IS Change");
            }
            return BadRequest("Not Change");

        }
        return BadRequest("Not exixt");



    }






    [HttpPost("ChangeEmail")]
    public async Task<ActionResult> ChangeEmail([FromBody] NewEmail Emails)
    {

        var user = await _manager.FindByEmailAsync(Emails.oldone);

        if (user != null)
        {
            // توليد توكن لتغيير الإيميل
            var token = await _manager.GenerateChangeEmailTokenAsync(user, Emails.newEmail);

            // تنفيذ التغيير
            var result = await _manager.ChangeEmailAsync(user, Emails.newEmail, token);

            if (result.Succeeded)
            {
                return Ok("Email changed successfully");
            }
            else
            {
                return BadRequest(result.Errors);
            }
        }
        return NotFound("User not found");

    }

    [HttpPost("Makeaddress")]
    public async Task<ActionResult> MakeAddress([FromBody] AddresaDTO addresaDTO)
    {
       var userName = User.Identity?.Name;

    if (string.IsNullOrEmpty(userName))
        return Unauthorized("User is not authenticated.");

    var foundUser = await _manager.FindByNameAsync(userName);
    if (foundUser == null)
        return NotFound("User not found.");

    var newAddr = new Address
    {
        IdUser = foundUser.Id,
        AddressLine1 = addresaDTO.AddressLine1,
        City = addresaDTO.City,
        State = addresaDTO.State,
        Country = addresaDTO.Country,
        PostalCode = addresaDTO.PostalCode,
        Phone = addresaDTO.Phone
    };

    await _applicationDbContext.Address.AddAsync(newAddr);

    try
    {
        await _applicationDbContext.SaveChangesAsync();
        return Ok("Address added successfully.");
    }
    catch (Exception ex)
    {
        // ممكن تضيف لوج هنا
        return BadRequest($"Failed to add address: {ex.Message}");
    }
    }

}


