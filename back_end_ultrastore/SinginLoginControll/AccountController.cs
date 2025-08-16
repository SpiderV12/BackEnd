
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
[AllowAnonymous]
[ApiController]
[Route("/api/[controller]")]
public class SingInprocess : ControllerBase


{
    public readonly ApplicationDbContext _dbcontext;
    public UserManager<User> _userManger;
    public readonly TwilioOTP twilioOTP;
    public readonly RoleManager<IdentityRole> _roleManger;
    public readonly SenGridlogic senGridlogic;
    public SingInprocess(TwilioOTP twilio,
     UserManager<User> userManager, SenGridlogic senGridlogicIn,
     ApplicationDbContext applicationDbContext, RoleManager<IdentityRole> roleManager)
    {

        twilioOTP = twilio;
        _userManger = userManager;
        senGridlogic = senGridlogicIn;
        _dbcontext = applicationDbContext;
        _roleManger = roleManager;
    }


    [HttpPost("Register")]
    public async Task<IActionResult> makeuser([FromBody] RegisterDTO register)
    {
        Console.WriteLine("VALUES COMMNG:" + register.username + " " + register.email);
        var newUser = new User
        {
            UserName = register.username,
            Email = register.email,
            PhoneNumber = register.codephone + register.phone
        };

        var UserAdd = await _userManger.CreateAsync(newUser, register.pass);
        if (UserAdd.Succeeded)
        {

            var Userdatil = new UserDatil
            {
                id = newUser.Id,
                Country = register.Country,
                age = register.age,
                User = newUser
            };

            _dbcontext.UserDatils.Add(Userdatil);
            newUser.userDatil = Userdatil;
            var SaveDatilruser = await _dbcontext.SaveChangesAsync();
            if (SaveDatilruser > 0)
            {
                return Ok("IS_CRETED");

            }
            else
            {
                return BadRequest("failure");

            }

        }
        else
        {
            return BadRequest("failure");

        }
    }

    [HttpPost("Register/GenOTP")]
    public async Task<IActionResult> GenCodeVerfinghphone([FromBody] verfyingPhone verfyingPhone)

    {
        Console.WriteLine("form" + verfyingPhone.phone);

        Console.WriteLine("i entt");

        bool isSend = await twilioOTP.SendOtpAsync(verfyingPhone.phone);
        if (isSend)
        {
            return Ok("SENDING");
        }
        else
        {
            return Ok("NOT_SENDING");
        }

    }
    [AllowAnonymous]
    [HttpPost("Register/GenOTP/isValid")]
    public async Task<IActionResult> VerfingCodehphone([FromBody] verfyingPhone verfyingPhone)
    {
        Console.WriteLine("Enter netghhd");
        var finduser = await _userManger.FindByNameAsync(verfyingPhone.username);
        if (finduser != null)
        {
            Console.WriteLine("the uzsern name od valdtn pgone :" + finduser.UserName);

            Console.WriteLine("code valded phone :" + verfyingPhone.code);
            bool isValid = await twilioOTP.checkcodeinput(verfyingPhone.code, verfyingPhone.phone);
            if (isValid)
            {
                finduser.PhoneNumberConfirmed = true;
                var updateuser = await _userManger.UpdateAsync(finduser);
                if (updateuser.Succeeded)
                {
                    Console.WriteLine("is valide code:" + verfyingPhone.code);
                    return Ok(true);

                }
                return Ok(false);
            }
            else
            {
                return Ok(false);
            }
        }
        else
        {
            return Ok(false);

        }


    }
    [HttpPost("Register/GenlinkverfyngEmail")]
    public async Task<bool> GenEmailverfyngemail([FromQuery] string username)
    {

        Console.WriteLine("username:" + username);
        var user = await _userManger.FindByNameAsync(username);
        var tokeGen = await _userManger.GenerateEmailConfirmationTokenAsync(user);
        string encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(tokeGen));

        string confirmationLink = $"http://localhost:5173/confirmemail?userId={user.Id}&token={encodedToken}";
        bool isSendng = await senGridlogic.GenCodeEmailandsendng(user.Email, confirmationLink);
        if (isSendng)
        {
            Console.WriteLine("emal senfing");
            return true;
        }
        else
        {
            return false;
        }
    }
    [HttpPost("Register/GenlinkverfyngEmail/isvalid")]
    public async Task<bool> VerfyingTokenEmail([FromBody] VerfyingTokenEmail verfying)
    {

        var finduser = await _userManger.FindByIdAsync(verfying.user_id);
        Console.WriteLine("user id form databse :" + finduser.Id);
        Console.WriteLine("user id form fornt-end  :" + verfying.user_id);

        Console.WriteLine("vusesr/:" + finduser?.UserName);
        if (finduser != null)
        {
            Console.WriteLine("vuser not ntll:" + finduser?.Id);

            var decodedBytes = WebEncoders.Base64UrlDecode(verfying.token);
            var normalToken = Encoding.UTF8.GetString(decodedBytes);
            var isverfyingtoken = await _userManger.ConfirmEmailAsync(finduser!, normalToken);
            Console.WriteLine("verfyinnnfg");

            if (isverfyingtoken.Succeeded)
            {
                Console.WriteLine("verfying tooken emal is true");
                return true;
            }
            else
            {
                return false;
            }

        }
        else
        {
            return false;
        }
    }


    [HttpPost("LoginForgetPss")]
    public async Task<ActionResult> ReSetPass([FromQuery] string usernamEmal)
    {
        Console.WriteLine("parmms:" + usernamEmal);
        var IsUser = await _userManger.FindByEmailAsync(usernamEmal);
        Console.WriteLine("enter" + IsUser.Email);
        if (IsUser != null)
        {
            Console.WriteLine("found:" + usernamEmal);

            var TokenRePass = await _userManger.GeneratePasswordResetTokenAsync(IsUser);
            string encodedToken = Uri.EscapeDataString(TokenRePass);

            string RePasslnk = $"http://localhost:5173/RePassword?userId={IsUser.Id}&token={encodedToken}";
            bool isSendng = await senGridlogic.GenCodeEmailandsendng(IsUser.Email, RePasslnk);
            if (isSendng)
            {
                Console.WriteLine("found:" + usernamEmal);

                return Ok("If the email exists, a reset link was sent.");

            }
            else
            {
                return Ok("click agin ");

            }


        }
        else
        {
            Console.WriteLine("not found:" + usernamEmal);

            return BadRequest("You dont Haava account");
        }

    }


    [HttpPost("LoginForgetPss/valdtnfToken")]
    public async Task<ActionResult> updatedPass([FromBody] ResetPasswordModel resetPassword)
    {
        Console.WriteLine("comng:" + resetPassword);
        Console.WriteLine("comng:" + resetPassword.ReEnter);

        var UserisExit = await _userManger.FindByIdAsync(resetPassword.IdUser);
        if (UserisExit != null)
        {
            if (resetPassword.Repass == resetPassword.ReEnter)
            {
                var Verfying = await _userManger.ResetPasswordAsync(UserisExit, resetPassword.TokenValdtinf
                , resetPassword.ReEnter);
                if (Verfying.Succeeded)
                {
                    return Ok(true);
                } else
                {
                    return BadRequest("Not Vaild Token");
                }
            }
            else
            {
                return BadRequest("");
            }

        }
        else
        {
                        return BadRequest("the user not Present" );

        }



    }
    
}